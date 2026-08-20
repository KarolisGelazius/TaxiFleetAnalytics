using L3_LD_L18;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace L3Tests
{
    [TestClass]
    public class DriverTests
    {
        [TestMethod]
        public void Driver_Equals_DifferentCarNumber_ReturnsFalse()
        {
            var d1 = new Driver("Jonas", "Jonaitis", "AAA111");
            var d2 = new Driver("Petras", "Petraitis", "BBB222");

            Assert.IsFalse(d1.Equals(d2));
        }

        [TestMethod]
        public void Driver_ToString_ContainsName()
        {
            var d = new Driver("Jonas", "Jonaitis", "AAA111");

            Assert.IsTrue(d.ToString().Contains("Jonas"));
        }

        [TestMethod]
        public void Driver_Header_IsNotEmpty()
        {
            var d = new Driver("Jonas", "Jonaitis", "AAA111");

            Assert.IsFalse(string.IsNullOrEmpty(d.Header));
        }

        [TestMethod]
        public void Driver_ObjectNotNull()
        {
            var d = new Driver("Jonas", "Jonaitis", "AAA111");

            Assert.IsNotNull(d);
        }
    }
}