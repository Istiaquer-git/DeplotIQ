using Microsoft.VisualStudio.TestTools.UnitTesting;
using DepotIQ.Core;

namespace DepotIQ.Tests
{
    [TestClass]
    public class UserContextTests
    {
        [TestMethod]
        public void Instance_ShouldReturnSingleton()
        {
            var instance1 = UserContext.Instance;
            var instance2 = UserContext.Instance;

            Assert.IsNotNull(instance1);
            Assert.IsNotNull(instance2);
            Assert.AreSame(instance1, instance2);
        }

        [TestMethod]
        public void SetUser_ShouldUpdateProperties()
        {
            var context = UserContext.Instance;
            context.SetUser(1, "Test User", "testuser");

            Assert.IsTrue(context.IsAuthenticated);
            Assert.AreEqual(1, context.UserId);
            Assert.AreEqual("Test User", context.Name);
            Assert.AreEqual("testuser", context.Username);
        }

        [TestMethod]
        public void Clear_ShouldResetProperties()
        {
            var context = UserContext.Instance;
            context.SetUser(1, "Test User", "testuser");
            context.Clear();

            Assert.IsFalse(context.IsAuthenticated);
            Assert.AreEqual(0, context.UserId);
            Assert.IsNull(context.Name);
            Assert.IsNull(context.Username);
        }
    }
}

