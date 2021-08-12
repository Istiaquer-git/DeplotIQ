using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using DepotIQ.Core;

namespace DepotIQ.Tests
{
    [TestClass]
    public class LoggerTests
    {
        [TestMethod]
        public void LogError_ShouldNotThrow()
        {
            try
            {
                Logger.LogError(new Exception("Test exception"), "TestContext");
            }
            catch
            {
                Assert.Fail("LogError should not throw exceptions");
            }
        }

        [TestMethod]
        public void LogInfo_ShouldNotThrow()
        {
            try
            {
                Logger.LogInfo("Test info message");
            }
            catch
            {
                Assert.Fail("LogInfo should not throw exceptions");
            }
        }

        [TestMethod]
        public void LogWarning_ShouldNotThrow()
        {
            try
            {
                Logger.LogWarning("Test warning message");
            }
            catch
            {
                Assert.Fail("LogWarning should not throw exceptions");
            }
        }
    }
}

