# Creating a Course

A course in Course As Code is a folder of plain text files: `YAML` files describe the course, its sections and its activities, and long texts can live in separate `Markdown` files. This page shows the minimum you need to create your own course.

!!! tip "Start from the example course"
    The easiest way to start is to copy the folder `Documentation/exampleCourse` from the repository and change it step by step. It contains every activity type that is currently supported.

## 1. Folder structure

```text
MyCourse/
|-- config.yaml              (required: settings of the whole course)
|-- sections.yaml            (required: list of the sections)
|-- Grading/                 (optional: grade categories and grading infos)
|-- Sections/
    |-- 01-Introduction/
        |-- section.yaml     (name of the section and its activities)
        |-- Activities/
            |-- welcome.yaml
            |-- content/
                |-- welcome.md
```

Course As Code stops with the error `Course is missing a config.yaml or sections.yaml file.` if one of the two required files is not in the root folder of the course.

## 2. Course settings: `config.yaml`

```YAML
CourseName: My first course
# ShortName has to be unique in the Moodle instance
ShortName: MyFirstCourse
Summary: A small course created with Course As Code.
Visible: true
StartDate: 01-01-2026 00:00
EndDate: 31-12-2026 23:59
```

Only `CourseName` is required. All other properties are listed in [Course Configuration](../YamlSchema/Config.md).

!!! warning "Grading files always come in pairs"
    If you set `GradeCategoriesPath`, also set `GradingInfosPath`, otherwise reading the course fails. A `GradingInfosPath` without `GradeCategoriesPath` is ignored. See [Grading](../Grading/index.md).

## 3. Sections: `sections.yaml` and `section.yaml`

`sections.yaml` in the root folder lists the sections in the order in which they appear in Moodle:

```YAML
Sections:
  - SectionPath: Sections/01-Introduction
```

Each section folder contains a `section.yaml` with the name of the section and the activities in it:

```YAML
SectionName: Introduction
Summary: Welcome to the course.
VisibleToStudents: true
Activities:
  - ActivityFilePath: Activities/welcome.yaml
```

The paths are relative to the file they are written in. More details: [Sections](../YamlSchema/Sections.md).

## 4. Activities

Every activity has its own YAML file. `Type` and `Name` are required for all activities:

```YAML
Type: url
Name: Course as Code Documentation
Description: Our documentation.
URL: https://davimalu.github.io/course-as-code/
```

Which further properties exist depends on the type. See the [Activities Overview](../YamlSchema/Activities/index.md) for the list of supported types and their properties.

## 5. Long texts in Markdown files

A Text and Media Area (label) can take its text from a `Markdown` file instead of a long YAML string:

```YAML
Type: label
Name: Welcome
Format: markdown
Content:
  - Type: markdown
    ContentFilePath: ./content/welcome.md
```

The path in `ContentFilePath` is relative to the YAML file. If the file does not exist, an error is written to the log. More details: [Text and Media Area](../YamlSchema/Activities/TextMediaArea.md).

## 6. Defaults for many activities at once

To avoid repeating the same settings in every file, Course As Code reads default values from `defaults` folders. When a YAML file is read, it looks for these files in the folder of the file and then in every parent folder up to the course folder:

- `defaults/default.yaml`: applies to every file of the folder (and the folders below it)
- `defaults/default_<type>.yaml`: applies only to one kind of file, e.g. `default_page.yaml` for pages

A file in a deeper folder overrides the values from a higher folder, and the settings written in the activity file itself override all defaults. This is called *Cascading Config*. It is only partly finished, see the [Roadmap](../Development/Roadmap.md).

## 7. Next steps

When the course is ready, generate the Moodle backup file and import it into Moodle:

```bash
dotnet run --project CourseAsCode -- -i path/to/MyCourse -o path/to/output
```

- [Exporting the Course as a Moodle Backup File (.mbz)](./Exporting_A_Course.md)
- [Importing the Course into your local Moodle Instance](./Importing_A_Course.md)
