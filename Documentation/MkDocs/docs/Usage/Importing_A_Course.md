# Importing a Course into Moodle

CourseAsCode offers two ways to get a generated course into your Moodle instance:
1. **Automatic Deployment via CLI** (recommended during development and CI/CD)
2. **Manual Import via Moodle Web UI**

---

## 1. Automatic Deployment

When running CourseAsCode, you can instruct it to automatically restore the generated `.mbz` file directly into a running Moodle instance right after compilation.

### Commands

=== "Automatic Container Detection (--upload or -u)"
    ```bash
    # Build and automatically detect running Moodle container:
    CourseAsCode -i "/path/to/course" -o "/path/to/output" --upload
    
    # Or using the shorthand flag:
    CourseAsCode -i "/path/to/course" -o "/path/to/output" -u

    # When running from source:
    dotnet run --project CourseAsCode/CourseAsCode.csproj -i "Documentation/exampleCourse" -o "output" --upload
    ```
    This automatically locates an active Docker container containing `moodle` in its name and restores the backup.

=== "Explicit Container Target (--deploy <container>)"
    ```bash
    # Build and deploy to a specific Docker container by name or ID:
    CourseAsCode -i "/path/to/course" -o "/path/to/output" --deploy course-as-code-moodle-1

    # When running from source:
    dotnet run --project CourseAsCode/CourseAsCode.csproj -i "Documentation/exampleCourse" -o "output" --deploy course-as-code-moodle-1
    ```
    Useful when you have multiple Moodle containers running simultaneously or want to pin deployment to a specific environment.

---

## 2. How Automatic Deployment Works Behind the Scenes

The deployment workflow is handled by `CourseAsCode.Uploader` without requiring browser automation or Moodle login credentials:

1. **Zipping:** The course XML files and assets are packed into `<output>/backup-moodle2-course-...mbz`.
2. **Container Discovery:** Resolves the Docker container name (either from `--deploy <name>` or automatically with `--upload`).
3. **Transfer:** Copies the `.mbz` into `/tmp/moodle_restore_<guid>.mbz` inside the container using `docker cp`.
4. **Restoration:** Invokes Moodle's built-in administration script via:
   ```bash
   docker exec <container> php /opt/bitnami/moodle/admin/cli/restore_backup.php --file=/tmp/moodle_restore_<guid>.mbz --categoryid=1
   ```
5. **ID Extraction:** Reads stdout to verify completion and extracts the newly generated Moodle Course ID (e.g. `Restored Course ID: 33`).
6. **Cleanup:** Automatically removes the temporary `.mbz` file from `/tmp` inside the container.

> [!TIP]
> For detailed architectural diagrams and class structures, see the [Uploader & Deployment Architecture](../Architecture/Uploader.md) documentation.

---

## 3. Manual Upload of an Existing `.mbz` File

If you already have a compiled `.mbz` file and want to deploy it to Moodle manually, you can execute the exact commands that CourseAsCode runs internally:

```bash
# 1. Copy the backup file into the running Moodle container
docker cp "path/to/course.mbz" course-as-code-moodle-1:/tmp/course.mbz

# 2. Run Moodle's native restore CLI script
docker exec course-as-code-moodle-1 php /opt/bitnami/moodle/admin/cli/restore_backup.php --file=/tmp/course.mbz --categoryid=1

# 3. Clean up the temporary file in the container
docker exec course-as-code-moodle-1 rm -f /tmp/course.mbz
```

---

## 4. Manual Import via the Moodle Web UI

If Docker CLI access is unavailable or you prefer importing through the web browser:

1. Open your browser and navigate to your Moodle instance (e.g. `http://localhost`).
2. Log in with teacher or administrative credentials.
3. Go to **Site administration** > **Courses** > **Restore course**.
4. Drag and drop your generated `.mbz` file into the *Import a backup file* area.
5. Click **Restore this course**.
6. Follow the on-screen steps:
   - **Confirm:** Review backup details, course activities, and settings.
   - **Destination:** Select **Restore as a new course** and choose the destination category.
   - **Settings & Schema:** Verify activity names and content.
   - **Review & Process:** Click **Perform restore**.
7. Once finished, click **Continue** to open your freshly imported course.

---

## 5. Troubleshooting & FAQ

??? question "Error: 'No running Moodle container found'"
    * Ensure your Docker engine is running (`docker info`).
    * Check if your Moodle container is running via `docker ps`.
    * If you started Moodle with Docker Compose, start the environment with `docker compose up -d`.
    * If your container has a non-standard name, pass it explicitly using `--deploy <container-name>`.

??? question "Error: 'File was not found' during restore"
    * Check that the output directory exists and CourseAsCode has write permissions to create the `.mbz` file.

??? question "Which category is the course restored into?"
    * By default, automatic deployment restores courses into category `1` (*Miscellaneous*).
    * You can reorganize or move courses into other categories inside Moodle under **Site administration > Courses > Manage courses and categories**.
