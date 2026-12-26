using Quantify.NET.Exceptions;
using Quantify.NET.Parsing;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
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
            return TryParse(s, provider, ParsingOptions.Default, out quantity);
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
        [Obsolete("Use the overload with ParsingOptions instead, e.g. ParsingOptions.Strict to throw when the unit is ambiguous.")]
        public static bool TryParse<TValue>(string s, IFormatProvider? provider, bool throwWhenAmbiguous, [NotNullWhen(true)] out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            return TryParse(s, provider, throwWhenAmbiguous ? ParsingOptions.Strict : ParsingOptions.FirstMatch, out quantity);
        }

        /// <summary>
        /// Tries to parse a quantity of the given value type from the given string representation.
        /// </summary>
        /// <typeparam name="TValue">The type of the quantity value.</typeparam>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">
        /// The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>. When several quantities have a unit matching
        /// the input, the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects the unit, and thereby the quantity.
        /// </param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed and, when ambiguous, resolved; otherwise, false.</returns>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous and the resolver does not accept that, e.g. <see cref="AmbiguousUnitResolver.Strict"/>.</exception>
        public static bool TryParse<TValue>(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IQuantity<TValue>? quantity) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            if (TryParseAny(s, provider, options, out quantity, out var unresolved))
            {
                return true;
            }

            if (unresolved is not null)
            {
                throw AmbiguousUnitResolver.CreateException(s, unresolved);
            }

            quantity = null;
            return false;
        }

        /// <summary>
        /// Parses a quantity of the given value type from the given string representation.
        /// </summary>
        /// <typeparam name="TValue">The type of the quantity value.</typeparam>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">
        /// The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>. When several quantities have a unit matching
        /// the input, the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects the unit, and thereby the quantity.
        /// </param>
        /// <returns>The parsed quantity.</returns>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous and the resolver does not resolve it.</exception>
        /// <exception cref="ArgumentException">The input is not a quantity of any known type.</exception>
        public static IQuantity<TValue> Parse<TValue>(string s, IFormatProvider? provider = null, ParsingOptions? options = null) where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            ArgumentNullException.ThrowIfNull(s);
            if (TryParseAny(s, provider, options, out IQuantity<TValue>? quantity, out var unresolved))
            {
                return quantity;
            }

            if (unresolved is not null)
            {
                throw AmbiguousUnitResolver.CreateException(s, unresolved);
            }

            throw new ArgumentException($"'{s}' is not recognized as a valid quantity of any type", nameof(s));
        }

        /// <summary>
        /// Tries to parse a quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed; otherwise, false.</returns>
        public static bool TryParse(string s, IFormatProvider? provider, [NotNullWhen(true)] out IQuantity<double>? quantity)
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
        [Obsolete("Use the overload with ParsingOptions instead, e.g. ParsingOptions.Strict to throw when the unit is ambiguous.")]
        public static bool TryParse(string s, IFormatProvider? provider, bool throwWhenAmbiguous, [NotNullWhen(true)] out IQuantity<double>? quantity)
        {
            return TryParse<double>(s, provider, throwWhenAmbiguous ? ParsingOptions.Strict : ParsingOptions.FirstMatch, out quantity);
        }

        /// <summary>
        /// Tries to parse a quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">
        /// The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>. When several quantities have a unit matching
        /// the input, the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects the unit, and thereby the quantity.
        /// </param>
        /// <param name="quantity">The parsed quantity, if successful.</param>
        /// <returns>True if the quantity was successfully parsed and, when ambiguous, resolved; otherwise, false.</returns>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous and the resolver does not accept that, e.g. <see cref="AmbiguousUnitResolver.Strict"/>.</exception>
        public static bool TryParse(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IQuantity<double>? quantity)
        {
            return TryParse<double>(s, provider, options, out quantity);
        }

        /// <summary>
        /// Parses a quantity from the given string representation.
        /// </summary>
        /// <param name="s">The string representation of the quantity.</param>
        /// <param name="provider">An optional format provider.</param>
        /// <param name="options">
        /// The parsing options, <see cref="ParsingOptions.Default"/> when <see langword="null"/>. When several quantities have a unit matching
        /// the input, the <see cref="ParsingOptions.AmbiguousUnitResolver"/> selects the unit, and thereby the quantity.
        /// </param>
        /// <returns>The parsed quantity.</returns>
        /// <exception cref="AmbiguousUnitException">The unit is ambiguous and the resolver does not resolve it.</exception>
        /// <exception cref="ArgumentException">The input is not a quantity of any known type.</exception>
        public static IQuantity<double> Parse(string s, IFormatProvider? provider = null, ParsingOptions? options = null)
        {
            return Parse<double>(s, provider, options);
        }

        /// <summary>
        /// Tries to parse a quantity of any type. When the resolver leaves an ambiguity unresolved, <paramref name="unresolved"/> holds the candidate units.
        /// </summary>
        private static bool TryParseAny<TValue>(string s, IFormatProvider? provider, ParsingOptions? options, [NotNullWhen(true)] out IQuantity<TValue>? quantity,
            out IReadOnlyList<IUnit>? unresolved)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        {
            unresolved = null;
            quantity = null;
            if (string.IsNullOrWhiteSpace(s))
            {
                return false;
            }

            options ??= ParsingOptions.Default;
            var resolver = options.AmbiguousUnitResolver;
            var unitText = QuantityHelper.TrySplit(s, provider, out _, out var unitPart)
                ? unitPart.Trim().ToString()
                : s.Trim();

            AmbiguousUnitResolver.Preference? preference = null;
            IQuantity<TValue>? preferredQuantity = null;
            List<IUnit> evaluated = new();
            List<IUnit>? unresolvedCandidates = null;
            foreach (var q in QuantityList.GetQuantities().OrderBy(q => q.GetDimensions()).ThenByDescending(q => q.ParsePriority))
            {
                try
                {
                    if (q.TryParse<TValue>(s, provider, options, out var qParsed))
                    {
                        IUnit unit = ((IQuantityWithUnit<TValue>)qParsed).Unit;
                        if (unresolvedCandidates is not null)
                        {
                            unresolvedCandidates.Add(unit);
                            continue;
                        }

                        evaluated.Add(unit);
                        IUnit? previous = preference?.Unit;
                        preference = resolver.GetPreferredUnit(unitText, previous, unit);

                        if (unit.Equals(preference?.Unit))
                        {
                            preferredQuantity = qParsed;
                        }

                        if (preference is { Continue: false })
                        {
                            if (preference.Value.Unit is null)
                            {
                                unresolvedCandidates = evaluated;
                                continue;
                            }

                            quantity = preferredQuantity;
                            return quantity is not null;
                        }
                    }
                }
                catch (AmbiguousUnitException ex) when (ex.UnitText == unitText)
                {
                    unresolvedCandidates ??= evaluated;
                    unresolvedCandidates.AddRange(ex.Candidates);
                }
            }

            if (unresolvedCandidates is not null)
            {
                unresolved = unresolvedCandidates;
                return false;
            }

            if (preferredQuantity is not null)
            {
                quantity = preferredQuantity;
                return true;
            }

            return false;
        }
    }
}
