using CourseAsCode.Model.Defaults.Activities.Resources;
using CourseAsCode.Readers.Helper;
using CourseAsCode.Readers.YAML.Model;
using NUnit.Framework;

namespace CourseAsCode.Readers.Tests.Helper
{
    [TestFixture]
    public class AssignmentDefaultsValidationTests
    {
        private readonly YamlFileReaderHelper _helper = new();

        [Test]
        public void AssignmentWithoutIntro_CanBeDeserialized()
        {
            const string yaml = """
                Type: ASSIGNMENT
                Name: Test Assignment
                Description: Test description
                """;

            var result = _helper.DeserializeFromContent<YamlAssignment>(yaml);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Intro, Is.Null);
        }

        [Test]
        public void AssignmentWithIntro_PreservesExplicitValue()
        {
            const string yaml = """
                Type: ASSIGNMENT
                Name: Test Assignment
                Intro: Custom assignment instructions
                """;

            var result = _helper.DeserializeFromContent<YamlAssignment>(yaml);

            Assert.That(result.Intro, Is.EqualTo("Custom assignment instructions"));
        }
    }
}
