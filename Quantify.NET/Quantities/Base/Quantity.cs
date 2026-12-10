using Quantify.NET.Quantities.Base.Contracts;
using System;
using System.Linq;
using System.Numerics;

namespace Quantify.NET.Quantities.Base
{
    /// <summary>
    /// Utility class for working with quantities.
    /// </summary>
    public static class Quantity
    {
        /// <summary>
        /// Tries to parse a quantity of the given value type from the given string representation.
        /// </summary>
        /// <typeparam name="TValue">The type of the quantity value.</typeparam>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
        public static bool TryParse<TValue>(string s, IFormatProvider? provider, out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            foreach (var q in QuantityList.GetQuantities().OrderBy(q => q.GetDimensions()).ThenByDescending(q => q.ParsePriority))
            {
                if (q.TryParse<TValue>(s, provider, out var qParsed))
                {
                    quantity = qParsed;
                    return true;
                }
            }

            quantity = null;
            return false;
        }

        /// <summary>
        /// Tries to parse a quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
        public static bool TryParse(string s, IFormatProvider? provider, out IQuantity<double>? quantity)
        {
            return TryParse<double>(s, provider, out quantity);            
        }
    }
}
