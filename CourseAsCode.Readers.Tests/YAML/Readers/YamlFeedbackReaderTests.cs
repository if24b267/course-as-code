using CourseAsCode.Model.Activities.Resources;
using CourseAsCode.Readers.Helper;
using CourseAsCode.Readers.Interfaces;
using CourseAsCode.Readers.YAML.Model;
using CourseAsCode.Readers.YAML.Readers;

namespace CourseAsCode.Readers.Tests.YAML.Readers
{
    [TestFixture]
    public class YamlFeedbackReaderTests : TestBase
    {
        private YamlFeedbackReader _reader;
        private IYamlFileReaderHelper _mockYamlFileReader;

        [SetUp]
        public void Setup()
        {
            _mockYamlFileReader = Substitute.For<IYamlFileReaderHelper>();

            _mockYamlFileReader.DeserializeFromFile<YamlFeedback>(Arg.Any<string>())
                .Returns(callInfo =>
                {
                    var path = callInfo.Arg<string>();
                    if (!File.Exists(path))
                    {
                        return null;
                    }

                    var content = File.ReadAllText(path);
                    if (content.Contains("Name:"))
                    {
                        return new YamlFeedback
                        {
                            Name = "Course Feedback",
                            Description = "Feedback Description",
                        };
                    }

                    // Throw exception for invalid files
                    throw new YamlDotNet.Core.YamlException("Required property missing");
                });

            _mockYamlFileReader.ValidateObject(Arg.Any<object>())
                .Returns(new List<System.ComponentModel.DataAnnotations.ValidationResult>());

            _reader = new YamlFeedbackReader(_mockYamlFileReader);
            ValueKeeper.CurrentActivityId = 1;
        }

        [Test]
        public void Read_FileDoesNotExist_ReturnsNull()
        {
            // Arrange
            var nonExistentPath = Path.Combine(TempDirectory, "nonexistent.yaml");

            // Act
            var result = _reader.Read(nonExistentPath);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void Read_ValidFile_ReturnsFeedback()
        {
            // Arrange
            string testYamlContent = @"
                Name: Course Feedback
                Description: Feedback Description
            ";
            var validFilePath = CreateTestYamlFile("valid_feedback.yaml", testYamlContent);

            // Act
            var result = _reader.Read(validFilePath);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.Name, Is.EqualTo("Course Feedback"));
                Assert.That(result.Description, Is.EqualTo("Feedback Description"));
            });
        }

        [Test]
        public void Read_MissingNameField_ReturnsNull()
        {
            // Arrange
            string testYamlContent = @"
                Description: Feedback without name
            ";
            var invalidFilePath = CreateTestYamlFile("invalid_feedback.yaml", testYamlContent);

            // Act
            var result = _reader.Read(invalidFilePath);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void Read_UsesCurrentActivityId()
        {
            // Arrange
            string testYamlContent = @"
                Name: Course Feedback
            ";
            var validFilePath = CreateTestYamlFile("valid_feedback.yaml", testYamlContent);
            ValueKeeper.CurrentActivityId = 42;

            // Act
            var result = _reader.Read(validFilePath);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result.ActivityId, Is.EqualTo(42));
            });
        }
    }
}
