# Cascading YAML Defaults

CourseAsCode supports **cascading YAML defaults** so that recurring settings for activities, quizzes, forums, assignments, and questions do not have to be repeated in every single YAML file.

---

## 1. How It Works

When `YamlFileReaderHelper.DeserializeFromFile<T>(filePath)` reads a YAML file inside a course directory, it automatically walks upward from the file's directory to the course root and checks for a `defaults/` folder at each level.

Within each `defaults/` directory, two files are supported:
* **`default.yaml`** — generic defaults applied to all YAML types at or below this directory.
* **`default_<type>.yaml`** — type-specific defaults matching the target reader model name (without the `Yaml` prefix, lowercase), for example:
  * `default_quiz.yaml`
  * `default_assignment.yaml`
  * `default_forum.yaml`
  * `default_question.yaml`

### Directory Example

```text
myCourse/
├── config.yaml
├── sections.yaml
├── defaults/
│   ├── default.yaml               # Applied to everything in the course
│   ├── default_quiz.yaml          # Applied to all quizzes
│   ├── default_assignment.yaml    # Applied to all assignments
│   ├── default_forum.yaml         # Applied to all forums
│   └── default_question.yaml      # Applied to all questions in questionpool/
├── questionpool/
│   └── quiz-questions.yaml
└── Sections/
    └── 03-Quizzes/
        ├── defaults/
        │   └── default_quiz.yaml  # Overrides course-level quiz defaults for this section
        └── Activities/
            └── QUIZ_quizzes.yaml  # Overrides all inherited defaults
```

---

## 2. Merge Precedence (`YamlMerger`)

Defaults are deep-merged from the most general level down to the specific file using `YamlMerger.MergeYamlStrings(baseYaml, overrideYaml)`:

1. Course-root `defaults/default.yaml` *(lowest priority)*
2. Course-root `defaults/default_<type>.yaml`
3. Section-level `defaults/default.yaml`
4. Section-level `defaults/default_<type>.yaml`
5. Activity / Question YAML file itself *(highest priority)*

### Merge Rules
* **Nested mappings (dictionaries):** Deep-merged recursively key by key.
* **Scalar values:** The more specific file overwrites the inherited default value.
* **Lists / sequences:** The more specific list replaces the inherited list.

---

## 3. Overwrite Hints in the VS Code Extension

The VS Code Extension (`CourseAsCode.VsExtension`) includes `cascadeValidator.ts`, which resolves the same parent `defaults/` chain while you edit a YAML file:

* When a property in your activity or question file **overrides a value** already defined in a parent `defaults/default.yaml` or `defaults/default_<type>.yaml`, VS Code displays an **informational hint diagnostic** directly on that key showing which default file and value are being overridden.
* This makes it immediately visible which settings are inherited vs. intentionally customized, without having to open the default files manually.

---

## 4. Creating Questions with the VS Code Extension

In addition to cascading defaults, the VS Code Extension provides the **`CourseAsCode: Create Question`** command (`courseascodetools.createQuestion`):

1. Prompts you to pick one of the **13 supported Moodle question types**.
2. Prompts for a filename and sanitizes it automatically.
3. Scans `questionpool/` to assign the next unique `QuestionId` (`max(existing) + 1`), preventing ID collisions on Moodle import.
4. Creates the new YAML file in `questionpool/` from the corresponding template and opens it in the editor.
