# Moodle Backup File (`.mbz`) Overview

Moodle allows courses to be exported and imported in the form of backup files. These files have the extension `.mbz` (*Moodle Backup Zip*) and are **gzipped TAR archives (`.tar.gz`)** containing a collection of XML files and binary course assets. These XML files represent all aspects of the course, including the course structure, sections, activities, question bank, gradebook, user roles, files, and settings.

Because modern Moodle versions package `.mbz` files as `.tar.gz` rather than standard ZIP files, tools that expect plain ZIP headers may fail to open them. You can extract any `.mbz` archive cleanly using `tar` (available natively on Linux, macOS, and Windows 10/11 PowerShell or WSL):

```bash
tar -xzf backup-moodle2-course-ID-YYYYMMDD-HHMM.mbz
```

The extracted files will be placed in the current working directory.

> [!TIP]
> CourseAsCode generates this exact directory and XML structure via `CourseAsCode.Writers`, packs it into a `.mbz` archive, and can automatically restore it into Moodle using `--upload` (see [Importing a Course](../Usage/Importing_A_Course.md) and [Uploader & Deployment Architecture](../Architecture/Uploader.md)).

## Folder Structure
Once the files have been extracted, we can observe the following folder structure:


``` sh
📦course_backup
┣ 📂activities #(1)
┃ ┣ 📂url_1 
┃ ┣ ┣ 📜calendar.xml
┃ ┣ ┣ 📜comments.xml
┃ ┣ ┣ 📜competencies.xml
┃ ┣ ┣ 📜completion.xml
┃ ┣ ┣ 📜filters.xml
┃ ┣ ┣ 📜grade_history.xml
┃ ┣ ┣ 📜grades.xml
┃ ┣ ┣ 📜inforef.xml #(2)
┃ ┣ ┣ 📜modules.xml
┃ ┣ ┣ 📜roles.xml
┃ ┣ ┣ 📜url.xml
┃ ┣ ┗ 📜xapistate.xml
┃ ┣ 📂resource_2
┃ ┣ ┣ 📜resource.xml #(3)
┃ ┣ ┗ ...
┃ ┣ 📂label_3
┃ ┣ ┣ 📜label.xml
┃ ┣ ┗ ...
┃ ┣ 📂quiz_4
┃ ┣ ┣ 📜quiz.xml
┃ ┣ ┗ ...
┃ ┗ 📂assign_5
┃ ┣ ┣ 📜assign.xml
┃ ┣ ┗ ...
┣ 📂course
┃ ┣ 📜calendar.xml
┃ ┣ 📜comments.xml
┃ ┣ 📜competencies.xml
┃ ┣ 📜completionDefaults.xml
┃ ┣ 📜contentbank.xml
┃ ┣ 📜course.xml
┃ ┣ 📜enrolments.xml
┃ ┣ 📜filters.xml
┃ ┣ 📜inforef.xml
┃ ┗ 📜roles.xml
┣ 📂files #(4)
┃ ┗ 📂4e
┃   ┗ 📜4e3d7ade69bbaeaacd2e664327cc7e9952b0fbf0
┣ 📂sections #(5)
┃ ┣ 📂section_1
┃ ┃ ┣ 📜inforef.xml
┃ ┃ ┗ 📜section.xml
┃ ┣ 📂section_2
┃ ┃ ┣ 📜inforef.xml
┃ ┃ ┗ 📜section.xml
┃ ┗ 📂section_3
┃   ┗ ...
┣ 📜badges.xml
┣ 📜completion.xml
┣ 📜files.xml
┣ 📜grade_history.xml
┣ 📜gradebook.xml
┣ 📜groups.xml
┣ 📜moodle_backup.xml
┣ 📜outcomes.xml
┣ 📜questions.xml
┣ 📜roles.xml
┣ 📜scales.xml
┗ 📜users.xml
```

1. The `activities` directory contains subdirectories for each activity in the course. Each activity has its own set of XML files that describe its properties and settings. The names of these directories are generated based on the activity type (their internal moodle name) and a unique identifier which corresponds to the `ActivityID`.

2. The contents of this file differ from activity to activity. It is a reference file that points to other resources used within the activity. The file is usually empty unless the activity contains specific references to other resources or files. However, the basic structure of the file is the same for every activity.

3. Each activity contains almost the same basic set of XML files (`calendar.xml`, `comments.xml`, etc.), which hardly differ from each other. The only file that differs from activity to activity is the `*.xml` file that is named after the activity (e.g., `url.xml`, `quiz.xml`, `assign.xml`, etc.). This file contains the specific information for the respective activity, and its structure differs from activity to activity.

4. The `files` directory contains all files associated with this course. The files are stored by Moodle without file extensions, and the filenames are SHA-1 hashes calculated from the raw file bytes. Each file is stored in a subdirectory named after the first two characters of its hash (for example `files/4e/4e3d7ade69bbaeaacd2e664327cc7e9952b0fbf0`). In C#, this hash is computed using `SHA1.HashData(fileBytes)` and formatted as lowercase hexadecimal.

5. The `sections` directory contains a subdirectory for each section in the course, named `section_<SectionID>`. Each section is described by two XML files: `section.xml` and `inforef.xml`. `inforef.xml` is a reference file which — even if the section contains other resources — may remain empty. `section.xml`, on the other hand, contains metadata about the section (`name`, `summary`, `sequence` of activity module IDs, and visibility).

---

## Detailed Backup File References

### Core Structure
* [Base Structure](./Base_Structure.md) — Root XML files (`moodle_backup.xml`, `course.xml`, `files.xml`, `sections/`, `gradebook.xml`)

### Activity Backup XML Files
* [Assignment (`assign.xml`)](./Activities/Assignment.md)
* [Choice (`choice.xml`)](./Activities/Choice.md)
* [Feedback (`feedback.xml`)](./Activities/Feedback.md)
* [File / Resource (`resource.xml`)](./Activities/File.md)
* [Folder (`folder.xml`)](./Activities/Folder.md)
* [Forum (`forum.xml`)](./Activities/Forum.md)
* [Label / Text and Media Area (`label.xml`)](./Activities/Label.md)
* [Page (`page.xml`)](./Activities/Page.md)
* [Quiz (`quiz.xml`)](./Activities/Quiz.md)
* [URL (`url.xml`)](./Activities/URL.md)
* [Wiki (`wiki.xml`)](./Activities/Wiki.md)

### Question Type Backup XML Files
* [CodeRunner](./QuestionTypes/CodeRunner.md)
* [Dropdown](./QuestionTypes/Dropdown.md)
* [Drag and Drop / Matching](./QuestionTypes/DragAndDropText.md)