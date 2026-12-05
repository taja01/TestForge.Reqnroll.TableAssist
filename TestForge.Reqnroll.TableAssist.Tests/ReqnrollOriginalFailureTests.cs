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
        public void Helper_CreateInstance_ConstructorOnlyType_FailsClearly()
        {
            var table = new DataTable("FirstName", "CompanyName");
            table.AddRow("Ada", "Analytical Engines");

            var exception = Assert.Throws<InvalidOperationException>(() =>
                table.CreateInstance<ConstructorOnlyModel>());

            Assert.That(exception!.Message, Does.Contain("Could not create an instance"));
        }

        [Test]
        public void Helper_CreateInstance_PrivateConstructorType_FailsClearly()
        {
            var table = new DataTable("Name");
            table.AddRow("Private");

            var exception = Assert.Throws<InvalidOperationException>(() =>
                table.CreateInstance<PrivateConstructorModel>());

            Assert.That(exception!.Message, Does.Contain("Could not create an instance"));
        }

        [Test]
        public void Helper_CreateInstance_ConstructorOnlyType_FactorySucceeds()
        {
            var table = new DataTable("FirstName", "CompanyName");
            table.AddRow("Ada", "Analytical Engines");

            var result = table.CreateInstance(() => new ConstructorOnlyModel("Analytical Engines"));

            Assert.That(result.FirstName, Is.EqualTo("Ada"));
            Assert.That(result.CompanyName, Is.EqualTo("Analytical Engines"));
        }

        [Test]
        public void CreateSet_NullTable_ThrowsArgumentNullException()
        {
            DataTable table = null!;

            Assert.Throws<ArgumentNullException>(() =>
                DataTableExtensions.CreateSet<RequiredInitOnlyModel>(table));
        }

        [Test]
        public void CreateInstance_EmptyTable_ThrowsArgumentException()
        {
            var table = new DataTable("Name");

            Assert.Throws<ArgumentException>(() =>
                table.CreateInstance<RequiredInitOnlyModel>());
        }

        [Test]
        public void CreateInstance_HorizontalMultipleRows_ThrowsArgumentException()
        {
            var table = new DataTable("Name");
            table.AddRow("Ada");
            table.AddRow("Grace");

            Assert.Throws<ArgumentException>(() =>
                table.CreateInstance<RequiredInitOnlyModel>());
        }

        [Test]
        public void CreateSet_UnknownMemberByDefault_ThrowsInvalidOperationException()
        {
            var table = new DataTable("Name", "Unknown");
            table.AddRow("Ada", "Value");

            Assert.Throws<InvalidOperationException>(() =>
                DataTableExtensions.CreateSet<RequiredInitOnlyModel>(table));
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
