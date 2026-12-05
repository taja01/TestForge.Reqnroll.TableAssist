using Reqnroll;

namespace TestForge.Reqnroll.TableAssist.Tests
{
    [TestFixture]
    public class ReqnrollOriginalFailureTests
    {
        private sealed class ConstructorOnlyModel(string companyName)
        {
            public string FirstName { get; set; } = string.Empty;
            public string CompanyName { get; } = companyName;
        }

        private sealed class PrivateConstructorModel
        {
            private PrivateConstructorModel()
            {
            }

            public string Name { get; set; } = string.Empty;
        }

        private sealed class RequiredInitOnlyModel
        {
            public required string Name { get; init; }
        }

        [Test]
        public void CreateInstance_ConstructorOnlyType_FailsWithoutFactory()
        {
            var table = new DataTable("FirstName", "CompanyName");
            table.AddRow("Ada", "Analytical Engines");

            Assert.That(
                () => table.CreateInstance<ConstructorOnlyModel>(),
                Throws.Exception,
                "Reqnroll should fail when no parameterless constructor can be used.");
        }

        [Test]
        public void CreateSet_ConstructorOnlyType_FailsWithoutFactory()
        {
            var table = new DataTable("FirstName", "CompanyName");
            table.AddRow("Ada", "Analytical Engines");

            Assert.That(
                () => table.CreateSet<ConstructorOnlyModel>(),
                Throws.Exception,
                "Reqnroll should fail when no parameterless constructor can be used.");
        }

        [Test]
        public void CreateInstance_PrivateConstructorType_FailsWithoutFactory()
        {
            var table = new DataTable("Name");
            table.AddRow("Private");

            Assert.That(
                () => table.CreateInstance<PrivateConstructorModel>(),
                Throws.Exception,
                "Reqnroll should fail when it cannot access a parameterless constructor.");
        }

        [Test]
        public void CreateInstance_RequiredInitOnlyProperty_SetsValueSuccessfully()
        {
            var table = new DataTable("Name");
            table.AddRow("Ada");

            var result = table.CreateInstance<RequiredInitOnlyModel>();

            Assert.That(result.Name, Is.EqualTo("Ada"));
        }
    }
}
