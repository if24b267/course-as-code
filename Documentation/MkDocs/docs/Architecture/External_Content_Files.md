# External Content Files — Concept (CAC-360 / CAC-361)

!!! warning "Proposed functionality"
This document describes a proposed extension of Course as Code. Currently, external Markdown files are supported in Text and Media Areas. The functionality described for other activities is not implemented yet.

## 1. Motivation

Long text fields inside YAML files can make course configurations difficult to read and maintain.

The goal is to separate course configuration from textual content by storing longer texts in external Markdown files.

## 2. Existing implementation

Text and Media Areas already support external Markdown files using `ContentFilePath`.

Example:

```yaml
Type: TEXT_AND_MEDIA_AREA
Name: Introduction
Format: markdown
Content:
    - Type: markdown
      ContentFilePath: ./content/introduction.md
```

The `YamlTextMediaAreaReader` resolves the path relative to the YAML file and loads the content using `File.ReadAllText()`.

## 3. Relevant YAML fields

The following fields were identified in the existing YAML models:

| Model              | Existing field | Proposed field        |
| ------------------ | -------------- | --------------------- |
| YamlAssignment     | Intro          | IntroFilePath         |
| YamlPage           | Intro          | IntroFilePath         |
| YamlPage           | Content        | ContentFilePath       |
| YamlForum          | Intro          | IntroFilePath         |
| YamlWiki           | Intro          | IntroFilePath         |
| YamlWikiPage       | CachedContent  | CachedContentFilePath |
| YamlQuestion       | QuestionText   | QuestionTextFilePath  |
| YamlActivity       | Description    | DescriptionFilePath   |
| YamlQuestionAnswer | AnswerText     | AnswerTextFilePath    |
| YamlHint           | HintText       | HintTextFilePath      |

These fields are candidates for future implementation.

## 4. Proposed syntax

The proposed solution uses explicit file-reference properties such as `IntroFilePath` and `QuestionTextFilePath`.

### Assignment — Before

```yaml
Type: ASSIGNMENT
Name: Homework
Intro: |
    Write a short report about your project.
    Include an introduction and a conclusion.
```

### Assignment — After (proposed)

```yaml
Type: ASSIGNMENT
Name: Homework
IntroFilePath: ./content/homework.md
```

The external file `content/homework.md` contains:

```markdown
# Homework

Write a short report about your project.

Include an introduction and a conclusion.
```

### Page — Before

```yaml
Type: PAGE
Name: Introduction
Content: |
    Welcome to the course.
    This page contains the course introduction.
```

### Page — After (proposed)

```yaml
Type: PAGE
Name: Introduction
ContentFilePath: ./content/introduction.md
```

### Quiz question — Proposed

```yaml
QuestionTextFilePath: ./questions/question-01.md
```

This example shows the proposed field, not a complete quiz configuration.

## 5. Proposed rules

1. Relative paths are resolved relative to the YAML file's directory.
2. Existing inline text fields remain supported.
3. External files are loaded before conversion to the internal Moodle model.
4. If inline text and a file reference are both explicitly provided, a validation error should be reported.
5. Missing or unreadable files should produce clear errors containing the referenced path.
6. Empty files should be validated according to the requirements of the corresponding text field.
7. Referenced paths should be restricted to permitted course directories.

These rules require team approval before implementation.

## 6. Markdown and GIFT

### Markdown

Markdown (`.md`) is suitable for long descriptions, assignment instructions, page content and question text.

### GIFT

GIFT is a Moodle format for importing questions and answers. It should not be treated as ordinary Markdown text.

A possible future syntax is:

```yaml
QuestionFilePath: ./questions/questions.gift
```

This is only a concept. GIFT parsing and question mapping would require separate implementation.

## 7. Implementation considerations

A reusable file resolver could:

- Resolve paths relative to the YAML file.
- Read external files as UTF-8.
- Check whether referenced files exist.
- Return meaningful errors.
- Be reused by different activity readers.

Default values and required-field validation must also be considered.

## 8. Proposed test scenarios

| Test case                          | Expected behavior                   |
| ---------------------------------- | ----------------------------------- |
| Existing inline text               | Continues to work                   |
| Valid Markdown reference           | Loads external content              |
| Missing file                       | Reports a clear error               |
| Inline text and file path provided | Reports a validation error          |
| Nested relative path               | Resolves relative to YAML directory |
| Invalid path                       | Reports an error                    |
| Empty file                         | Validated for the target field      |

## 9. Open decisions

The team should clarify:

- Which fields should be supported first?
- Should a shared file resolver be introduced?
- How should defaults interact with file references?
- Should GIFT import be a separate feature?
- Which directories are permitted for referenced files?

**Status:** Concept proposal. Implementation requires a separate task.
