using System;

namespace L3_LD_L18
{
    /// <summary>
    /// Class representing a car
    /// </summary>
    public class Car : IComparable<Car>, IEquatable<Car>, IFormattable
    {
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string CarNumbers { get; set; }
        public int ManufacturingYear { get; set; }
        public int Mileage { get; set; }

        /// <summary>
        /// Returns formatted table header for car output
        /// </summary>
        public string Header
        {
            get
            {
                return String.Format("| {0,-15} | {1,-15} | {2,-15} | {3,6} | {4,10} |", "Manufacturer", "Model", "Car Numbers", "Year", "Mileage");
            }
        }

        /// <summary>
        /// Default constructor
        /// </summary>
        public Car() { }

        /// <summary>
        /// Creates a car object with all properties initialized
        /// </summary>
        /// <param name="manufacturer">car manufacturer</param>
        /// <param name="model">car model</param>
        /// <param name="carNumbers">car liscense plate number</param>
        /// <param name="manufacturingYear">the cars manufacturing year</param>
        /// <param name="mileage">cars mileage</param>
        public Car(string manufacturer, string model, string carNumbers, int manufacturingYear, int mileage)
        {
            Manufacturer = manufacturer;
            Model = model;
            CarNumbers = carNumbers;
            ManufacturingYear = manufacturingYear;
            Mileage = mileage;
        }

        /// <summary>
        /// Compares cars by mileage
        /// </summary>
        /// <param name="other">Another car object</param>
        /// <returns>Negative if this car has lower mileage, zero if equal, positive if greater mileage</returns>
        public int CompareTo(Car other)
        {
            if (other == null) return 1;

            // ascending mileage (small → large)
            return this.Mileage.CompareTo(other.Mileage);
        }

        /// <summary>
        /// Checks if two car objects are equal
        /// </summary>
        /// <param name="other">Another car object</param>
        /// <returns>True if all properties match</returns>
        public bool Equals(Car other)
        {
            if (other == null) return false;

            return Manufacturer == other.Manufacturer &&
                   Model == other.Model &&
                   CarNumbers == other.CarNumbers &&
                   ManufacturingYear == other.ManufacturingYear &&
                   Mileage == other.Mileage;
        }

        /// <summary>
        /// Converts car object to formatted string for table output
        /// </summary>
        /// <returns>Formatted string representation of car</returns>
        public override string ToString()
        {
            return String.Format(
                "| {0,-15} | {1,-15} | {2,-15} | {3,6} | {4,10} |",
                Manufacturer, Model, CarNumbers, ManufacturingYear, Mileage);
        }
    }
}