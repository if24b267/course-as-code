# Importing a Course into Moodle

## Automatic Deployment

To automatically restore your course into Moodle, use the `--deploy <container>` flag when running CourseAsCode:

```bash
# Build and automatically restore into the given Moodle Docker container:
CourseAsCode -i "/path/to/course" -o "/path/to/output" --deploy course-as-code-moodle-1

# When running from source:
dotnet run --project CourseAsCode/CourseAsCode.csproj -i "Documentation/exampleCourse" -o "output" --deploy course-as-code-moodle-1
```

`<container>` is the name or ID of the Docker container running Moodle (see `docker ps`). If you don't know it, use `--upload` (or `-u`) instead: it does the same, but detects a running container whose name contains `moodle` automatically.

This compiles your course into a `.mbz` file and immediately restores it as a new course into category `1` (Miscellaneous).

### How it works

Deployment is abstracted by the `IDeployer` interface (`CourseAsCode.Uploader`), implemented by `MoodleDeployer`. It uses Moodle's own CLI restore script:

1. `docker cp <file>.mbz <container>:/tmp/...` copies the backup into the container.
2. `docker exec <container> php /opt/bitnami/moodle/admin/cli/restore_backup.php --file=... --categoryid=1` restores it.
3. The temporary file is removed from the container again.

We chose this approach over automating the web UI (Playwright, see `MoodleUploader`) because:

- `restore_backup.php` is Moodle's official, stable restore entry point; UI automation breaks whenever the Moodle UI changes.
- No login credentials and no browser installation are required.
- The restore runs synchronously and reports success via its exit code, independent of the *asynchronous backup/restore* setting.

The trade-off: the Moodle instance must run in a Docker container reachable via `docker exec` (e.g. the local setup from [Moodle Environment Setup](Moodle_Environment_Setup.md)). Remote Moodle servers are not supported.

### Complete workflow with the local test instance (Windows)

If you do not have a Moodle yet, the script `scripts/setup-test-moodle.ps1` starts a local test instance in Docker and prepares it for `--deploy`. You need Docker Desktop and the .NET SDK.

```powershell
# 1. Start and prepare the test Moodle (takes a few minutes the first time)
powershell -ExecutionPolicy Bypass -File scripts\setup-test-moodle.ps1

# 2. Build the example course and restore it into the instance
dotnet run --project CourseAsCode -- -i Documentation\exampleCourse -o C:\temp\out --deploy course-as-code-moodle-1

# 3. Open http://localhost, log in and check the new course

# Reset everything to a clean state (deletes all Moodle data!)
docker compose down -v
```

What the script does:

1. Starts Moodle and MariaDB with `docker compose up`.
2. Waits until Moodle answers on `http://localhost` and the CLI scripts are available.
3. Turns off asynchronous backup/restore, so the CLI restore runs synchronously.
4. Creates a small dummy course (`DUMMY`). This is a workaround for the known issue that the first import into a completely empty instance fails (see [Known Issues](../Development/Known_Issues.md)).

This test instance is only meant for development. Its default settings (e.g. the Moodle default login) must never be used for a real instance. More background: [Moodle Environment Setup](Moodle_Environment_Setup.md).

### Log output

CourseAsCode writes its log to two places, and each has its own level:

| Target | Default level | Meaning |
| --- | --- | --- |
| Console | `Info` | Progress, warnings and errors |
| Log file `logs/app.log` (next to the executable) | `Trace` | Everything; the file is overwritten on every start |

Both levels can be changed per run:

| Option | Effect |
| --- | --- |
| `--log-level <Level>` | Level for the console |
| `--log-file-level <Level>` | Level for the log file |
| `-v`, `--verbose` | Shortcut for `--log-level Debug` |
| `-q`, `--quiet` | Shortcut for `--log-level Error` (only errors on the console) |

Allowed levels, from most to least detailed: `Trace`, `Debug`, `Info`, `Warn`, `Error`, `Fatal`, `Off`.

```bash
# Detailed output on the console while searching for a problem:
CourseAsCode -i course -o output --deploy course-as-code-moodle-1 -v

# Quiet console, but keep the complete log in the file (default for the file):
CourseAsCode -i course -o output --upload -q

# Console: only warnings and errors, file: only Debug and above:
CourseAsCode -i course -o output --log-level Warn --log-file-level Debug
```

The messages `DONE!` and `Moodle course restore succeeded!` are always printed, regardless of the log level. The default levels are defined in `CourseAsCode/NLog.config`.

### Troubleshooting

| Problem | Cause and solution |
| --- | --- |
| `No such container: moodle` | No Moodle container is running. Check with `docker ps` and start the instance (see the setup script above), or pass the correct name with `--deploy <container>`. |
| The first import into a new instance fails | Known issue for empty instances. The setup script avoids it by creating a dummy course. Without the script, create any course once manually. |
| Deleting a course in Moodle fails with `Unable to acquire a lock for caching` | Files in `moodledata` belong to `root` instead of `daemon`. Fix: `docker exec course-as-code-moodle-1 chown -R daemon:daemon /bitnami/moodledata`, then `docker exec -u daemon course-as-code-moodle-1 php /bitnami/moodle/admin/cli/purge_caches.php`. |
| Restore fails, the reason is unclear | Run again with `-v` or look into `logs/app.log`. |

---

## Manual Import via Web UI

If you build without `--deploy`/`--upload`, you can manually upload the `.mbz` file through the Moodle browser interface:

1. Log in to Moodle as an administrator or teacher.
2. Navigate to **Site administration** > **Courses** > **Restore course**.
3. Drag and drop your `.mbz` file into the upload box and click **Restore this course**.
4. Confirm the settings and select the destination category to finish the restore.
