# Platform, Uploader & Tooling Updates

This page summarizes the key architectural, tooling, and platform upgrades implemented in CourseAsCode across recent development sprints.

---

## 1. Automatic Moodle Restore via PHP CLI (`--upload` / `--deploy`)

* **New Project:** `CourseAsCode.Uploader` & `CourseAsCode.Uploader.Tests`
* **Replacement of Playwright:** The legacy Playwright browser-based uploader (`MoodleUploader`, `IMoodleUploader`, `MoodleUploaderOptions`) was completely removed along with its NuGet dependency.
* **Native PHP CLI Restore:** Implemented `IDeployer` / `MoodleDeployer`, `IMoodleCourseRestorer` / `MoodlePhpCliUploader`, and `IProcessRunner` / `ProcessRunner` to restore `.mbz` archives directly via Moodle's official `admin/cli/restore_backup.php` script inside Docker (`docker cp` → `docker exec php` → cleanup).
* **Automatic Container Discovery:** Passing `--upload` (or `-u`) automatically detects the running Moodle Docker container (filtering out database containers like MariaDB/MySQL). An explicit container can still be targeted via `--deploy <container>`.
* **Documentation:**
  * [Uploader & Deployment Architecture](../Architecture/Uploader.md)
  * [Importing a Course](../Usage/Importing_A_Course.md)
  * [Local End-to-End Testing (E2E)](../Usage/Local_End_to_End_Test.md)

---

## 2. `.NET 10.0` & Dependency Upgrade

* Upgraded all solution projects (`CourseAsCode`, `CourseAsCode.Model`, `CourseAsCode.Readers`, `CourseAsCode.Writers`, `CourseAsCode.Uploader`, and all test projects) to **`.NET 10.0`**.
* Updated NuGet packages across the solution (including `Microsoft.Extensions.*`, `NLog`, `YamlDotNet`, `NUnit 5`, `StyleCop.Analyzers`, `Roslynator`).
* Updated GitHub Actions CI setup (`.github/actions/setup/action.yml` and `.github/workflows/test.yml`) to build and test with `.NET 10.0`.
* Fixed `NUnit2059` analyzer diagnostics in `MoodlePhpCliUploaderTests.cs` by properly awaiting `Assert.ThrowsAsync`.

---

## 3. Cascading YAML Defaults & Activity Structure

* Implemented **`YamlMerger`** (`CourseAsCode.Readers/Helper/YamlMerger.cs`) and cascading resolution in **`YamlFileReaderHelper`** to inherit shared properties from `defaults/default.yaml` and `defaults/default_<type>.yaml` across course and section hierarchies.
* Extended the YAML course structure and sample courses (`exampleCourse`, `stproCourse`, `testCourse`) to use cascading defaults for activities and questions, removing redundant boilerplate.
* **Documentation:** [Cascading YAML Defaults](../Usage/Cascading_Defaults.md)

---

## 4. VS Code Extension Enhancements (`CourseAsCode.VsExtension`)

* **`Create Question` Command (`createQuestion.ts`):** Added interactive scaffolding for all 13 Moodle question types into `questionpool/` with automatic unique `QuestionId` generation (`nextQuestionId`).
* **Default Overwrite Hints (`cascadeValidator.ts`):** Added live diagnostics that highlight when a YAML property overrides an inherited value from a parent `defaults/` file.
