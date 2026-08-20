using System;

namespace L3_LD_L18
{
    /// <summary>
    /// Represents a driver with personal information and assigned car number
    /// </summary>
    public class Driver : IComparable<Driver>, IEquatable<Driver>, IFormattable
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string CarNumbers { get; set; }

        /// <summary>
        /// Returns formatted table header for displaying Driver data
        /// </summary>
        public string Header
        {
            get
            {
                return String.Format("| {0,-15} | {1,-15} | {2,-15} |", "First Name", "Last Name", "Car Numbers");
            }
        }

        /// <summary>
        /// Initializes an empty Driver object
        /// </summary>
        public Driver() { }

        /// <summary>
        /// Creates a Driver object with specified values
        /// </summary>
        /// <param name="firstName">Drivers first name</param>
        /// <param name="lastName">Drivers last name</param>
        /// <param name="carNumbers">Assigned car number</param>
        public Driver(string firstName, string lastName, string carNumbers)
        {
            FirstName = firstName;
            LastName = lastName;
            CarNumbers = carNumbers;
        }

        /// <summary>
        /// Compares two drivers for sorting (by last name, then first name, then car number)
        /// </summary>
        /// <param name="other">Another driver</param>
        /// <returns>Less than 0 if this is smaller, 0 if equal, greater than 0 if larger</returns>
        public int CompareTo(Driver other)
        {
            if (other == null) return 1;

            int result = LastName.CompareTo(other.LastName);
            if (result != 0) return result;

            result = FirstName.CompareTo(other.FirstName);
            if (result != 0) return result;

            return CarNumbers.CompareTo(other.CarNumbers);
        }

        /// <summary>
        /// Determines whether two drivers are equal
        /// </summary>
        /// <param name="other">Another driver</param>
        /// <returns>True if equal, otherwise false</returns>
        public bool Equals(Driver other)
        {
            if (other == null) return false;

            return FirstName == other.FirstName &&
                   LastName == other.LastName &&
                   CarNumbers == other.CarNumbers;
        }

        /// <summary>
        /// Returns a formatted string representation of the driver
        /// </summary>
        /// <returns>Formatted table row string</returns>
        public override string ToString()
        {
            return String.Format(
                "| {0,-15} | {1,-15} | {2,-15} |",
                FirstName, LastName, CarNumbers);
        }
    }
}