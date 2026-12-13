using System;
using System.IO;
using CourseAsCode.Model.Defaults.Activities.Resources;
using CourseAsCode.Readers.Helper;
using CourseAsCode.Readers.YAML.Readers;
using NUnit.Framework;

namespace CourseAsCode.Readers.Tests.YAML.Readers
{
    [TestFixture]
    public class YamlAssignmentReaderTests
    {
        private string _filePath = null!;

        [SetUp]
        public void SetUp()
        {
            _filePath = Path.Combine(
                Path.GetTempPath(),
                $"assignment-test-{Guid.NewGuid()}.yaml");

            ValueKeeper.GradingInfos ??= [];
        }

        [TearDown]
        public void TearDown()
        {
            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }
        }

        [Test]
        public void Read_WithoutIntro_UsesDefaultIntro()
        {
            File.WriteAllText(_filePath, """
                Type: ASSIGNMENT
                Name: Test Assignment
                Description: Test description
                """);

            var reader = new YamlAssignmentReader(new YamlFileReaderHelper());
            var result = reader.Read(_filePath);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Intro, Is.EqualTo(AssignmentDefaults.DEFAULT_INTRO));
        }

        [Test]
        public void Read_WithIntro_PreservesCustomIntro()
        {
            File.WriteAllText(_filePath, """
                Type: ASSIGNMENT
                Name: Test Assignment
                Intro: Custom assignment instructions
                """);

            var reader = new YamlAssignmentReader(new YamlFileReaderHelper());
            var result = reader.Read(_filePath);

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Intro, Is.EqualTo("Custom assignment instructions"));
        }
    }
}
