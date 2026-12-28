# Uploader & Deployment Architecture

The **Uploader** component (`CourseAsCode.Uploader`) is responsible for automatically deploying and restoring compiled Moodle backup files (`.mbz`) into a target Moodle environment.

---

## 1. Overview & High-Level Concept

When CourseAsCode compiles YAML and Markdown course definitions, it outputs a compressed `.mbz` archive (a standard Moodle course backup). Rather than requiring the user to manually log in to the Moodle web interface and click through the multi-step restore wizard, the Uploader component automates this entirely via Moodle's native administrative Command-Line Interface (`admin/cli/restore_backup.php`).

```puml
@startuml
skinparam BoxPadding 10
skinparam ParticipantPadding 10

actor User
participant "CourseAsCode CLI" as CLI
participant "IDeployer\n(MoodleDeployer)" as Deployer
participant "IMoodleCourseRestorer\n(MoodlePhpCliUploader)" as Restorer
participant "IProcessRunner" as Runner
participant "Docker Daemon" as Docker
participant "Moodle Container\n(PHP CLI)" as Moodle

User -> CLI: CourseAsCode -i ... -o ... --upload
CLI -> Deployer: DeployAsync(mbzPath, deployConfig)
Deployer -> Restorer: RestoreCourseAsync(mbzPath, categoryId)

Restorer -> Runner: docker inspect / docker ps (find container)
Runner -> Docker: inspect container state
Docker --> Restorer: containerName

Restorer -> Runner: docker cp <mbzPath> <container>:/tmp/moodle_restore_<guid>.mbz
Runner -> Docker: copy file to container
Docker --> Restorer: success

Restorer -> Runner: docker exec <container> php restore_backup.php --file=... --categoryid=1
Runner -> Docker: run restore_backup.php
Docker -> Moodle: execute restore
Moodle --> Docker: "Course id 33 restored successfully"
Docker --> Restorer: stdout / exit code 0

Restorer -> Runner: docker exec <container> rm -f /tmp/moodle_restore_<guid>.mbz (cleanup)
Runner -> Docker: remove temp file
Docker --> Restorer: deleted

Restorer --> Deployer: MoodleRestoreResult(Success=true, CourseId=33)
Deployer --> CLI: MoodleRestoreResult
CLI --> User: "Moodle course restore succeeded! Restored Course ID: 33"
@enduml
```

---

## 2. Component Design & Interfaces

The deployment subsystem follows clean architecture and dependency injection principles:

```
CourseAsCode.Uploader/
├── IDeployer.cs               # High-level deployment facade
├── MoodleDeployer.cs          # Implementation binding CLI configuration to the restorer
├── DeployConfig.cs            # Deployment options (target container, category ID)
├── IMoodleCourseRestorer.cs   # Core course restore interface
├── MoodlePhpCliUploader.cs    # Moodle PHP CLI restore engine
├── MoodlePhpCliOptions.cs     # Configuration options (timeouts, paths, execution mode)
├── MoodleRestoreResult.cs     # Immutable restore outcome record
├── IProcessRunner.cs          # Abstraction over system process execution
└── ProcessRunner.cs           # Implementation wrapping System.Diagnostics.Process
```

### `IDeployer` & `DeployConfig`
The public entry point consumed by `CourseAsCode.cs`:
* **`IDeployer`**: Defines `DeployAsync(string mbzFilePath, DeployConfig config, CancellationToken cancellationToken)`.
* **`DeployConfig`**:
  * `Target`: Name or ID of the Docker container. If `null` or empty, automatic container discovery is activated.
  * `CategoryId`: Moodle course category to restore into (default: `1` for *Miscellaneous*).

### `IMoodleCourseRestorer` & `MoodlePhpCliUploader`
Executes the lower-level restore protocol:
* Validates that the input `.mbz` file exists locally.
* Determines whether to run via **Docker** (`MoodleExecutionMode.Docker`) or **Local Process** (`MoodleExecutionMode.LocalProcess`).
* Resolves the target container name if in Docker mode.
* Manages temporary file lifecycle in the container.
* Parses stdout/stderr and extracts the resulting course ID.

### `IProcessRunner` & `ProcessRunner`
Decouples operating system process execution from business logic:
* Wraps `System.Diagnostics.Process` with asynchronous execution, timeout tracking, and `CancellationToken` support.
* Enables fast, deterministic unit testing without requiring Docker or Moodle via `MockProcessRunner`.

### `MoodleRestoreResult`
Immutable result record returning:
* `Success` (`bool`): Whether the restoration completed without error.
* `CourseId` (`int?`): The numerical ID of the newly restored course in Moodle.
* `ExitCode` (`int`): Process exit code from `docker exec` or `php`.
* `StandardOutput` (`string`): Raw stdout from the CLI restore script.
* `StandardError` (`string`): Raw stderr from the process.
* `ErrorMessage` (`string?`): Detailed error description if the operation failed.

---

## 3. Container Discovery Mechanism (`ResolveContainerNameAsync`)

When using `--upload` or omitting an explicit container target, `MoodlePhpCliUploader` resolves the active Moodle container dynamically:

1. **Direct Inspection:**  
   Queries `docker inspect -f "{{.State.Running}}" <configuredName>`. If the container exists and reports `true`, it is used directly.
2. **Dynamic Filtering:**  
   If the default container name is not running, it runs:
   ```bash
   docker ps --filter "name=moodle" --format "{{.Names}}"
   ```
   It iterates over the returned active containers, picking the first container containing `"moodle"` while explicitly skipping database containers (e.g., containers matching `"mariadb"` or `"mysql"`).
3. **Fallback / Error:**  
   If no running Moodle container is found, it raises an informative `InvalidOperationException` advising the user to check `docker ps` or verify that the local Moodle container is running.

---

## 4. Execution Protocol Step-by-Step

In **Docker Mode** (default):

1. **Validation:** Checks local `.mbz` file existence and non-zero length.
2. **Container Discovery:** Resolves target container (e.g. `course-as-code-moodle-1`).
3. **File Copy:** Copies the `.mbz` into the container's temporary directory:
   ```bash
   docker cp "/path/to/backup.mbz" "course-as-code-moodle-1:/tmp/moodle_restore_<guid>.mbz"
   ```
4. **Execution:** Executes Moodle's native restore script inside the container:
   ```bash
   docker exec course-as-code-moodle-1 php /opt/bitnami/moodle/admin/cli/restore_backup.php --file=/tmp/moodle_restore_<guid>.mbz --categoryid=1
   ```
5. **Output Extraction:** Evaluates process output. On success, Moodle emits:
   ```text
   -->Course id 33 restored successfully
   == Restoring finished ==
   ```
   A regex (`Course id (\d+) restored successfully`) extracts `CourseId = 33`.
6. **Guaranteed Cleanup:** A `finally` block executes:
   ```bash
   docker exec course-as-code-moodle-1 rm -f /tmp/moodle_restore_<guid>.mbz
   ```
   ensuring no residual `.mbz` files consume container storage.

---

## 5. Architectural Decision: Native PHP CLI vs. Browser UI Automation

Earlier iterations evaluated browser automation using **Microsoft Playwright** to simulate user login and wizard progression through the Moodle web UI. That approach was deprecated and removed in favor of Moodle's native CLI tool:

| Aspect | Browser Automation (Playwright) | Native PHP CLI (`restore_backup.php`) |
|---|---|---|
| **Speed** | 20–60+ seconds (browser launch, page rendering, animations) | **1–3 seconds** (direct PHP execution) |
| **Reliability** | Brittle; breaks with theme updates, DOM changes, or UI layout shifts | **Rock-solid**; official, version-stable administration script |
| **Dependencies** | Requires Node.js, Chromium binaries (~300MB), and Playwright driver | **Zero extra dependencies**; uses already existing Docker CLI |
| **Credentials** | Requires hardcoded or configured admin username & password | **No credentials needed**; runs with container-level administrator permissions |
| **Execution Mode** | Asynchronous in Moodle UI; requires polling for progress bars | **Synchronous**; reports exit code and course ID immediately |
