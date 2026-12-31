# Testing Strategy: External Course Content (Makrdown & GIFT)

## 1. Scope: What Is Tested
* **File References:**
  * Referenced file exists and is loaded properly.
  * Relative path resolution starting from the referencing YAML file's directory.
  * Missing referenced files: verifies that a proper error/exception is thrown (replacing the previous `null`-return behaviour in `YamlTextMediaAreaReader`).
* **Markdown Reading:**
  * Reading external `.md` files, preserving UTF-8 encoding, special characters, and Markdown formatting.
  * Handling of empty Markdown files.
* **GIFT Parser:**
  * Valid inputs for the supported question types: **Multiple Choice**, **True/False**, and **Short Answer** (including titles `::Title::`, comments `//` and feedback `#`, and escaped characters).
  * Malformed / invalid inputs (e.g., unclosed curly braces `{`, multiple-choice questions without a correct answer `=`, empty files, or unsupported question syntax).

> **Open Points (TBD):**
> * The exact YAML property naming and syntax for referencing external files across activity fields (`Intro`, `Content`, `QuestionText`, etc.) is currently being finalized in **CAC-361**.
> Exact exception types and error message formats for missing files are being defined in **CAC-369** / **CAC-368**.
> Once these tickets are resolved, the test assertions and specifications here will be updated accordingly.

## 2. How It Is Tested
* **Frameworks:** NUnit and NSubstitute.
* **Test Project:** All reader and parser tests are located in `CourseAsCode.Readers.Tests`.
* **Test Data:** Samle `.md`, `.gift`, and `.yaml` files (covering both valid and invalid cases) are stored in the `TestData` directory within the test project.

## 3. Running the Tests
Execute the test suite from the solution root using the .NET CLI:

```bash
dotnet test CourseAsCode.sln --no-restore
```

## 4. Out of Scope: What Is Not Tested
* **Actual Moodle Import:** Importing the generated `.mbz` backup archive into a live Moodle instance is not part of this automated test suite.