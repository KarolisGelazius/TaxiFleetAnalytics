using System;

namespace L3_LD_L18
{
    /// <summary>
    /// Represents a Taxi entity with information about car and driver
    /// </summary>
    public class Taxi : IComparable<Taxi>, IEquatable<Taxi>, IFormattable
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public int Age { get; set; }
        public string DriverName { get; set; }

        /// <summary>
        /// Returns formatted table header for displaying Taxi data
        /// </summary>
        public string Header
        {
            get
            {
                return String.Format("| {0,-15} | {1,-15} | {2,5} | {3,-20} |", "Manufacturer", "Model", "Age", "Driver");
            }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Taxi() { }

        /// <summary>
        /// Creates a Taxi object with given parameters
        /// </summary>
        /// <param name="manufacturer">Car manufacturer</param>
        /// <param name="model">Car model</param>
        /// <param name="age">Car age</param>
        /// <param name="driverName">Full name of driver</param>
        public Taxi(string manufacturer, string model, int age, string driverName)
        {
            Manufacturer = manufacturer;
            Model = model;
            Age = age;
            DriverName = driverName;
        }

        /// <summary>
        /// Compares two Taxi objects for sorting
        /// </summary>
        /// <param name="other">Another Taxi object</param>
        /// <returns>Negative if current is smaller, positive if greater, 0 if equal</returns>
        public int CompareTo(Taxi other)
        {
            if (other == null) return 1;

            int result = Manufacturer.CompareTo(other.Manufacturer);
            if (result != 0) return result;

            return Model.CompareTo(other.Model);
        }

        /// <summary>
        /// Checks if two Taxi objects are equal
        /// </summary>
        /// <param name="other">Another Taxi object</param>
        /// <returns>True if all fields are equal</returns>
        public bool Equals(Taxi other)
        {
            if (other == null) return false;

            return Manufacturer == other.Manufacturer &&
                   Model == other.Model &&
                   Age == other.Age &&
                   DriverName == other.DriverName;
        }

        /// <summary>
        /// Returns formatted string representation of Taxi object
        /// </summary>
        /// <returns>Formatted table row string</returns>
        public override string ToString()
        {
            return String.Format("| {0,-15} | {1,-15} | {2,5} | {3,-20} |", Manufacturer, Model, Age, DriverName);
        }
    }
}