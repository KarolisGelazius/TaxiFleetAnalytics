using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace L3_LD_L18
{
    /// <summary>
    /// Class for reading and writing data
    /// </summary>
    public static class InOutUtils
    {
        /// <summary>
        /// Reads drivers from file
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static LinkList<Driver> ReadDrivers(Stream stream)
        {
            LinkList<Driver> drivers = new LinkList<Driver>();

            using (StreamReader reader = new StreamReader(stream))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(';');

                    string firstName = values[0];
                    string lastName = values[1];
                    string carNumbers = values[2];

                    Driver driver = new Driver(firstName, lastName, carNumbers);
                    drivers.Append(driver);
                }
            }

            return drivers;
        }

        /// <summary>
        /// Reads car data from a given stream and stores it in a linked list.
        /// </summary>
        /// <param name="stream">Input stream containing car data</param>
        /// <returns>Linked list of Car objects</returns>
        public static LinkList<Car> ReadCars(Stream stream)
        {
            LinkList<Car> cars = new LinkList<Car>();

            using (StreamReader reader = new StreamReader(stream))
            {
                string line;

                while ((line = reader.ReadLine()) != null)
                {
                    string[] values = line.Split(';');

                    string manufacturer = values[0];
                    string model = values[1];
                    string carNumbers = values[2];
                    int year = int.Parse(values[3]);
                    int mileage = int.Parse(values[4]);

                    Car car = new Car(manufacturer, model, carNumbers, year, mileage);
                    cars.Append(car);
                }
            }

            return cars;
        }

        /// <summary>
        /// Writes a formatted table to a file.
        /// </summary>
        /// <typeparam name="T">Type of objects in the collection</typeparam>
        /// <param name="filePath">Path to the output file</param>
        /// <param name="list">Collection of objects to print</param>
        /// <param name="header">Header title for the table</param>
        public static void Print<T>(string filePath, IEnumerable<T> list, string header) where T : IComparable<T>, IEquatable<T>, IFormattable
        {
            T[] array = list.ToArray();
            
            string[] lines = new string[array.Length + 7];
            int index = 0;
            int size = array[0].ToString().Length;

            lines[index++] = new string('-', size);
            lines[index++] = string.Format("| {0,-51} ", header);
            lines[index++] = new string('-', size);

            lines[index++] = array[0].Header;
            lines[index++] = new string('-', size);

            for (int i = 0; i < array.Length; i++)
            {
                lines[index++] = array[i].ToString();
            }

            lines[index++] = new string('-', size);
            lines[index++] = "";

            File.AppendAllLines(filePath, lines);
        }

        /// <summary>
        /// Writes a list of unique manufacturers to a file in formatted form.
        /// </summary>
        /// <param name="filePath">Path to the output file</param>
        /// <param name="manufacturers">Linked list of manufacturer names</param>
        /// <param name="header">Header title for the section</param>
        public static void PrintUniqueManufacturers(string filePath, LinkList<string> manufacturers, string header)
        {
            int count = manufacturers.Count();

            string[] lines = new string[count + 7];
            int index = 0;

            lines[index++] = new string('-', 52);
            lines[index++] = String.Format("| {0, -48} |", header);
            lines[index++] = new string('-', 52);
            lines[index++] = String.Format("| {0, -48} |", "Manufacturers:");
            lines[index++] = new string('-', 52);

            var enumerator = manufacturers.GetEnumerator();

            for (int i = 0; i < count; i++)
            {
                enumerator.MoveNext();
                string item = enumerator.Current;

                lines[index++] = String.Format("| {0, -48} |", item);
            }

            lines[index++] = new string('-', 52);
            lines[index++] = "";

            File.AppendAllLines(filePath, lines);
        }

        /// <summary>
        /// Writes information about the most exploited car 
        /// </summary>
        /// <param name="filePath">Path to the output file</param>
        /// <param name="car">Most exploited car</param>
        /// <param name="driver">Driver of that car</param>
        /// <param name="header">Header title for the section</param>
        public static void PrintMostExploited(string filePath, Car car, Driver driver, string header)
        {
            string[] lines = new string[8];
            int index = 0;

            lines[index++] = new string('-', 77);
            lines[index++] = string.Format("| {0,-73} |", header);
            lines[index++] = new string('-', 77);

            lines[index++] = string.Format("| {0,-73} |", "Most exploited car:");
            lines[index++] = car.ToString();

            lines[index++] = string.Format("| {0,-73} |", "Driver:");
            lines[index++] = string.Format("| {0,-73} |", driver.FirstName + " " + driver.LastName);

            lines[index++] = new string('-', 77);

            File.AppendAllLines(filePath, lines);
        }
    }
}