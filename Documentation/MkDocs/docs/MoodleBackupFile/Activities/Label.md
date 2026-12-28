# Label / Text and Media Area (`label.xml`)

In Moodle, a **Text and Media Area** is internally represented as a `label` module (`modulename="label"`). It renders formatted text, headings, or embedded media directly on the course page. In the `.mbz` archive, it is written to `activities/label_<ActivityId>/label.xml` by `LabelWriter`.

---

## Directory Structure

```text
activities/label_<ActivityId>/
├── inforef.xml      # References embedded media files (if any)
├── label.xml        # Label title and rendered content
├── module.xml
└── ...
```

---

## XML Structure of `label.xml`

```xml
<?xml version="1.0" encoding="UTF-8"?>
<activity id="3" moduleid="3" modulename="label" contextid="3">
  <label id="3">
    <name>What is Course as Code?</name>
    <intro>&lt;h2&gt;What is Course as Code?&lt;/h2&gt;&lt;p&gt;Course as Code enables creating Moodle courses through YAML and Markdown.&lt;/p&gt;</intro>
    <introformat>1</introformat>
    <timemodified>1735400000</timemodified>
  </label>
</activity>
```

---

## Key Elements

| Element | Description |
| --- | --- |
| `name` | Internal/index title of the Text and Media Area. |
| `intro` | The actual content displayed directly on the Moodle course page (HTML or Markdown). |
| `introformat` | Format identifier for `intro` (`0` = Moodle Auto-Format, `1` = HTML, `2` = Plain Text, `4` = Markdown). |
| `timemodified` | Unix timestamp of the last modification. |
