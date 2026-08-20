using System;

namespace L3_LD_L18
{
    /// <summary>
    /// Interface used for objects that can be formatted for table output.
    /// </summary>
    public interface IFormattable
    {
        /// <summary>
        /// Gets the header string used for table column titles.
        /// </summary>
        string Header { get; }

        /// <summary>
        /// Converts the object data into a formatted string suitable for display.
        /// </summary>
        /// <returns>Formatted string representation of the object</returns>
        string ToString();
    }
}