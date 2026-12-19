using Quantify.NET.Exceptions;
using Quantify.NET.Quantities.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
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
        /// <remarks>The first quantity, based on complexity and parse priority, that was successfully parsed will be returned when multiple quantities match the input.</remarks>
        public static bool TryParse<TValue>(string s, IFormatProvider? provider, [NotNullWhen(true)] out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            return TryParse(s, provider, false, out quantity);
        }

        /// <summary>
        /// Tries to parse a quantity of the given value type from the given string representation.
        /// </summary>
        /// <typeparam name="TValue">The type of the quantity value.</typeparam>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="throwWhenAmbiguous">Whether to throw an exception when the unit is ambiguous.</param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
        /// <remarks>When <paramref name="throwWhenAmbiguous"/> is <see langword="false"/>, the method will return the first quantity, based on complexity and parse priority, that was successfully parsed.</remarks>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous.</exception>
        public static bool TryParse<TValue>(string s, IFormatProvider? provider, bool throwWhenAmbiguous, [NotNullWhen(true)] out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                quantity = null;
                return false;
            }

            HashSet<object> candidates = new();

            foreach (var q in QuantityList.GetQuantities().OrderBy(q => q.GetDimensions()).ThenByDescending(q => q.ParsePriority))
            {
                if (q.TryParse<TValue>(s, provider, out var qParsed))
                {
                    if (!throwWhenAmbiguous)
                    {
                        quantity = qParsed;
                        return true;
                    }

                    candidates.Add(qParsed);
                }
            }

            if (candidates.Count == 1)
            {
                quantity = (IQuantity<TValue>)candidates.First();
                return true;
            }

            if (candidates.Count > 1)
            {
                throw new AmbiguousUnitException($"The unit is ambiguous, it can be any of the following: {string.Join(", ", candidates.Select(c => c.GetType().Name))}");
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

        /// <summary>
        /// Tries to parse a quantity from the given string representation, optionally throwing an exception when the unit is ambiguous.
        /// </summary>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="throwWhenAmbiguous">Whether to throw an exception when the unit is ambiguous.</param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
        /// <remarks>When <paramref name="throwWhenAmbiguous"/> is <see langword="false"/>, the method will return the first quantity that was successfully parsed.</remarks>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous.</exception>
        public static bool TryParse(string s, IFormatProvider? provider, bool throwWhenAmbiguous, out IQuantity<double>? quantity)
        {
            return TryParse<double>(s, provider, throwWhenAmbiguous, out quantity);            
        }
    }
}
