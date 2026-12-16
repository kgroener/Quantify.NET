using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.Exceptions
{
    /// <summary>
    /// Exception thrown when a unit name or abbreviation is ambiguous.
    /// </summary>
    public class AmbiguousUnitException : ArgumentException
    {
        /// <summary>
        /// Creates a new instance of the <see cref="AmbiguousUnitException"/> class with a specified error message.
        /// </summary>
        /// <param name="message"></param>
        public AmbiguousUnitException(string message) : base(message)
        {
        }
    }
}
