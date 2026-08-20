using System;
using System.Collections.Generic;
using System.Linq;

namespace L3_LD_L18
{
    /// <summary>
    /// Class for solving main program tasks
    /// </summary>
    public static class TaskUtils
    {
        /// <summary>
        /// Creates a list of taxis by matching drivers with their cars
        /// </summary>
        /// <param name="drivers">List of drivers</param>
        /// <param name="cars">List of cars</param>
        /// <returns>List of taxis</returns>
        public static LinkList<Taxi> FindTaxis(LinkList<Driver> drivers, LinkList<Car> cars)
        {
            LinkList<Taxi> result = new LinkList<Taxi>();

            foreach (Driver driver in drivers)
            {
                foreach (Car car in cars)
                {
                    if (driver.CarNumbers == car.CarNumbers)
                    {
                        result.Append(new Taxi(
                            car.Manufacturer,
                            car.Model,
                            DateTime.Now.Year - car.ManufacturingYear,
                            driver.FirstName + " " + driver.LastName
                        ));
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Filters taxis by age interval [m1, m2]
        /// </summary>
        /// <param name="taxis">List of taxis</param>
        /// <param name="m1">Minimum age</param>
        /// <param name="m2">Maximum age</param>
        /// <returns>Filtered list of taxis</returns>
        public static LinkList<Taxi> FilterTaxisByAge(LinkList<Taxi> taxis, int m1, int m2)
        {
            LinkList<Taxi> result = new LinkList<Taxi>();

            foreach (Taxi taxi in taxis)
            {
                if (taxi.Age >= m1 && taxi.Age <= m2)
                    result.Append(taxi);
            }

            return result;
        }

        /// <summary>
        /// Gets unique manufacturers from taxi list
        /// </summary>
        /// <param name="taxis">List of taxis</param>
        /// <returns>List of unique manufacturer names</returns>
        public static LinkList<string> GetUniqueManufacturers(LinkList<Taxi> taxis)
        {
            LinkList<string> result = new LinkList<string>();

            foreach (Taxi taxi in taxis)
            {
                if (!result.Contains(taxi.Manufacturer))
                    result.Append(taxi.Manufacturer);
            }

            return result;
        }

        /// <summary>
        /// Finds the most exploited (highest mileage) car
        /// </summary>
        /// <param name="cars">List of cars</param>
        /// <returns>Car with highest mileage</returns>
        public static Car FindMostExploitedCar(LinkList<Car> cars)
        {
            Car max = null;

            var enumerator = cars.GetEnumerator();

            for (int i = 0; enumerator.MoveNext(); i++)
            {
                Car c = enumerator.Current;

                if (max == null || c.Mileage > max.Mileage)
                {
                    max = c;
                }
            }

            return max;
        }

        /// <summary>
        /// Finds the driver who owns a specific car
        /// </summary>
        /// <param name="drivers">List of drivers</param>
        /// <param name="carNumber">Car number to search</param>
        /// <returns>Driver who owns the car</returns>
        public static Driver FindDriverOfCar(LinkList<Driver> drivers, string carNumber)
        {
            Driver result = null;

            var enumerator = drivers.GetEnumerator();

            for (int i = 0; enumerator.MoveNext(); i++)
            {
                Driver d = enumerator.Current;

                if (d.CarNumbers == carNumber)
                {
                    result = d;
                    i = drivers.Count();
                }
            }

            return result;
        }
    }
}