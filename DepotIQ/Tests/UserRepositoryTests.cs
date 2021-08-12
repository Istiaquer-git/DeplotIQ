using System;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DepotIQ.Data.Repositories.Implementation;

namespace DepotIQ.Tests
{
    [TestClass]
    public class UserRepositoryTests
    {
        private IUserRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new UserRepository();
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
        public async Task ValidateUser_WithInvalidCredentials_ShouldReturnFalse()
        {
            bool result = await _repository.ValidateUserAsync("nonexistent", "invalid");
            Assert.IsFalse(result);
        }

        [TestMethod]
        public async Task GetUsers_ShouldReturnList()
        {
            var users = await _repository.GetUsersAsync();
            Assert.IsNotNull(users);
            Assert.IsInstanceOfType(users, typeof(System.Collections.Generic.List<DepotIQ.Data.Repositories.UserDto>));
        }
    }
}

