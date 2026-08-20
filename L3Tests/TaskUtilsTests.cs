using L3_LD_L18;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace L3Tests
{
    [TestClass]
    public class TaskUtilsTests
    {
        [TestMethod]
        public void FindTaxis_MatchingDriverAndCar_ReturnsTaxi()
        {
            var drivers = new LinkList<Driver>();
            var cars = new LinkList<Car>();

            drivers.Append(new Driver("Jonas", "Jonaitis", "AAA111"));
            cars.Append(new Car("Audi", "A4", "AAA111", 2015, 10));

            var result = TaskUtils.FindTaxis(drivers, cars);

            Assert.IsTrue(result.GetEnumerator().MoveNext());
        }

        [TestMethod]
        public void FilterTaxisByAge_ReturnsCorrectRange()
        {
            var taxis = new LinkList<Taxi>();
            taxis.Append(new Taxi("Audi", "A4", 5, "Jonas"));
            taxis.Append(new Taxi("BMW", "X5", 15, "Petras"));

            var result = TaskUtils.FilterTaxisByAge(taxis, 0, 10);

            var e = result.GetEnumerator();
            e.MoveNext();

            Assert.AreEqual(5, e.Current.Age);
        }

        [TestMethod]
        public void GetUniqueManufacturers_NoDuplicates()
        {
            var taxis = new LinkList<Taxi>();

            taxis.Append(new Taxi("Audi", "A4", 5, "Jonas"));
            taxis.Append(new Taxi("Audi", "A6", 6, "Petras"));

            var result = TaskUtils.GetUniqueManufacturers(taxis);

            int count = 0;
            foreach (var item in result)
                count++;

            Assert.AreEqual(1, count);
        }

        [TestMethod]
        public void FindMostExploitedCar_ReturnsMaxMileage()
        {
            var cars = new LinkList<Car>();

            cars.Append(new Car("Audi", "A4", "AAA", 2015, 10));
            cars.Append(new Car("BMW", "X5", "BBB", 2016, 50));

            var result = TaskUtils.FindMostExploitedCar(cars);

            Assert.AreEqual(50, result.Mileage);
        }
    }
}