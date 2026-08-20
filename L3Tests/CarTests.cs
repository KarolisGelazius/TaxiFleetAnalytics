using L3_LD_L18;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace L3Tests
{
    [TestClass]
    public class CarTests
    {
        [TestMethod]
        public void Car_CompareTo_SameMileage_ReturnsZero()
        {
            var a = new Car("Audi", "A4", "AAA111", 2015, 10);
            var b = new Car("Audi", "A4", "BBB222", 2015, 10);

            Assert.AreEqual(0, a.CompareTo(b));
        }

        [TestMethod]
        public void Car_CompareTo_LowerMileage_FirstIsSmaller()
        {
            var a = new Car("Audi", "A4", "AAA111", 2015, 5);
            var b = new Car("Audi", "A4", "BBB222", 2015, 10);

            Assert.IsTrue(a.CompareTo(b) < 0);
        }

        [TestMethod]
        public void Car_CompareTo_GreaterMileage_FirstIsGreater()
        {
            var a = new Car("Audi", "A4", "AAA111", 2015, 20);
            var b = new Car("Audi", "A4", "BBB222", 2015, 10);

            Assert.IsTrue(a.CompareTo(b) > 0);
        }

        [TestMethod]
        public void Car_Equals_SameCar_ReturnsTrue()
        {
            var a = new Car("BMW", "X5", "CCC333", 2018, 30);
            var b = new Car("BMW", "X5", "CCC333", 2018, 30);

            Assert.IsTrue(a.Equals(b));
        }

        [TestMethod]
        public void Car_Equals_DifferentCar_ReturnsFalse()
        {
            var a = new Car("BMW", "X5", "CCC333", 2018, 30);
            var b = new Car("Audi", "A4", "AAA111", 2015, 10);

            Assert.IsFalse(a.Equals(b));
        }

        [TestMethod]
        public void Car_ToString_NotEmpty()
        {
            var car = new Car("Audi", "A4", "AAA111", 2015, 10);

            Assert.IsFalse(string.IsNullOrEmpty(car.ToString()));
        }
    }
}