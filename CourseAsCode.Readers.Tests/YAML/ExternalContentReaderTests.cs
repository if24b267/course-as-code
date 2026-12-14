using CourseAsCode.Readers.YAML.Readers;

namespace CourseAsCode.Readers.Tests.YAML;

[TestFixture]
public class ExternalContentReaderTests : TestBase
{
    private string _externalContentDir;

    [SetUp]
    public void ExternalContentSetUp()
    {
        _externalContentDir = Path.Combine(TestDataPath, "ExternalContent");
    }

    [Test]
    public void TextMediaAreaReader_ValidMarkdownFile_ReadsContentCorrectly()
    {
        // Arrange
        var mdSourcePath = Path.Combine(_externalContentDir, "valid_page.md");
        var mdTargetPath = Path.Combine(TempDirectory, "valid_page.md");
        File.Copy(mdSourcePath, mdTargetPath);

        var yamlPath = CreateTestYamlFile("label.yaml", @"
Type: label
Name: External Content Test
Format: markdown
Content:
    - Type: markdown
      ContentFilePath: ./valid_page.md
");
        var reader = new YamlTextMediaAreaReader();

        // Act
        var result = reader.Read(yamlPath);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Content, Does.Contain("# Course as Code: External Markdown"));
        Assert.That(result.Content, Does.Contain("ä, ö, ü, ß"));
    }

    [Test]
    public void FileReferenceHelper_MissingFile_ThrowsException()
    {
        // Arrange
        var yamlPath = CreateTestYamlFile("missing_ref.yaml", @"
Type: label
Name: Missing File Test
Format: markdown
Content:
    - Type: markdown
      ContentFilePath: ./does_not_exist.md
");
        var reader = new YamlTextMediaAreaReader();

        // Act & Assert
        Assert.Throws<FileNotFoundException>(() => reader.Read(yamlPath));
    }

    [Test]
    public void PageReader_ExternalMarkdownContentAndIntro_LoadsBothFiles()
    {
        // Arrange
        var mdSourcePath = Path.Combine(_externalContentDir, "valid_page.md");
        File.Copy(mdSourcePath, Path.Combine(TempDirectory, "content.md"));
        File.Copy(mdSourcePath, Path.Combine(TempDirectory, "intro.md"));

        // Act & Assert
        Assert.Fail("Pending implementation of external Markdown support in YamlPageReader.");
    }
}
