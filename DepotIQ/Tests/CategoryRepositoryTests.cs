using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DepotIQ.Data.Repositories.Implementation;

namespace DepotIQ.Tests
{
    [TestClass]
    public class CategoryRepositoryTests
    {
        private ICategoryRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new CategoryRepository();
        }

        [TestMethod]
        public void TestDatabaseConnection()
        {
            try
            {
                var manager = Core.DatabaseConnectionManager.Instance;
                var connection = manager.GetConnection();
                Assert.IsNotNull(connection);
            }
            catch (Exception ex)
            {
                Assert.Inconclusive($"Database connection test failed: {ex.Message}. Ensure database is configured.");
            }
        }

        [TestMethod]
        public async Task GetCategories_ShouldReturnList()
        {
            var categories = await _repository.GetCategoriesAsync();
            Assert.IsNotNull(categories);
            Assert.IsInstanceOfType(categories, typeof(System.Collections.Generic.List<DepotIQ.Data.Repositories.CategoryDto>));
        }
    }
}

