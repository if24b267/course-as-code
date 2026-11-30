using CourseAsCode.Readers.Helper;
using CourseAsCode.Readers.YAML.Model;
using CourseAsCode.Readers.YAML.Readers;

namespace CourseAsCode.Readers.Tests.YAML.Readers
{
    [TestFixture]
    public class YamlQuizReaderTests : TestBase
    {
        private YamlQuizReader _reader;

        [SetUp]
        public void Setup()
        {
            // Echter Helper statt Mock: der Fehler entsteht beim Deserialisieren
            _reader = new YamlQuizReader(new YamlFileReaderHelper());
            ValueKeeper.CurrentActivityId = 1;
            ValueKeeper.GradingInfos = new List<YamlGradingInfo>();  
        }

        [Test]
        public void Read_QuizWithoutOpeningAndClosingTime_TimesAreNull()
        {
            // Arrange
            var yamlContent = @"
Name: Test Quiz
";
            var filePath = CreateTestYamlFile("quiz.yaml", yamlContent);

            // Act
            var result = _reader.Read(filePath);

            // Assert: Default ist null (keine zeitliche Einschränkung), nicht DateTime.MinValue
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.OpenTime, Is.Null);
                Assert.That(result.CloseTime, Is.Null);
            });
        }

        [Test]
        public void Read_QuizWithOpeningAndClosingTime_TimesAreParsed()
        {
            // Arrange
            var yamlContent = @"
Name: Test Quiz
OpeningTime: 01-12-2026 10:00
ClosingTime: 08-12-2026 23:59
";
            var filePath = CreateTestYamlFile("quiz.yaml", yamlContent);

            // Act
            var result = _reader.Read(filePath);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.Not.Null);
                Assert.That(result!.OpenTime, Is.EqualTo(new DateTime(2026, 12, 1, 10, 0, 0)));
                Assert.That(result.CloseTime, Is.EqualTo(new DateTime(2026, 12, 8, 23, 59, 0)));
            });
        }
    }
}