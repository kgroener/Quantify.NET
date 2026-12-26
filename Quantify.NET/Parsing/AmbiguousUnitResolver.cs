using Quantify.NET.Exceptions;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;

namespace Quantify.NET.Parsing
{
    /// <summary>
    /// Resolves a unit that matches units of several quantities, e.g. <c>cs</c> is both the centisecond and the standard cup (<c>cₛ</c>
    /// written with its ASCII postfix). Used when parsing a unit or quantity of any quantity type, see <see cref="ParsingOptions.AmbiguousUnitResolver"/>.
    /// It also resolves a composite unit with several readings, e.g. <c>kcal/(m·h·°C)</c> where <c>m</c> is both the meter and the minute
    /// and <c>h</c> both the hour and the hand, which reads as kilocalorie per hour per meter per degree Celsius and as kilocalorie per minute
    /// per hand per degree Celsius. The readings of a composite unit are offered in order of preference, the one with the fewest non-metric units first.
    /// </summary>
    /// <remarks>
    /// Use one of the predefined resolvers (<see cref="FirstMatch"/>, <see cref="Strict"/>, <see cref="PreferMetric"/> or create a custom resolver.
    /// </remarks>
    public abstract class AmbiguousUnitResolver
    {
        /// <summary>
        /// Selects the first candidate, i.e. the unit of the least complex quantity with the highest parse priority. This is the default.
        /// </summary>
        public static AmbiguousUnitResolver FirstMatch { get; } = new FirstMatchResolver();

        /// <summary>
        /// Throws an <see cref="AmbiguousUnitException"/> when the unit is ambiguous.
        /// </summary>
        public static AmbiguousUnitResolver Strict { get; } = new StrictResolver();

        /// <summary>
        /// Prefers the candidate composed of the fewest non-metric units (e.g. the centisecond over the standard cup for <c>cs</c>).
        /// When several candidates are equally metric, the first of them is selected.
        /// </summary>
        public static AmbiguousUnitResolver PreferMetric { get; } = new PreferMetricResolver();

        /// <summary>
        /// The result of <see cref="GetPreferredUnit(string, IUnit?, IUnit)"/>, indicating the preferred unit or that the ambiguity cannot be resolved.
        /// </summary>
        public readonly struct Preference
        {
            /// <summary>
            /// Creates a new preference result.
            /// </summary>
            /// <param name="unit"></param>
            /// <param name="continue"></param>
            public Preference(IUnit? unit, bool @continue)
            {
                Unit = unit;
                Continue = @continue;
            }

            /// <summary>
            /// The preferred unit, or <see langword="null"/> when the ambiguity cannot be resolved.
            /// </summary>
            public IUnit? Unit { get; }

            /// <summary>
            /// Indicates whether the resolver should continue to the next candidate, or whether the ambiguity cannot or has been resolved.
            /// </summary>
            public bool Continue { get; }

            /// <summary>
            /// No preference, the resolver does not prefer any of the candidates, leads to an AmbiguousUnitException.
            /// </summary>
            public static Preference None => new Preference(null, false);

            /// <summary>
            /// Indicates that the resolver prefers the specified unit, and that it should continue to the next candidate.
            /// </summary>
            /// <param name="unit"></param>
            /// <returns></returns>
            public static Preference For(IUnit unit) => new Preference(unit, true);
            
            /// <summary>
            /// Indicates that the resolver prefers the specified unit, and that it should not look at any further candidates.
            /// </summary>
            /// <param name="unit"></param>
            /// <returns></returns>
            public static Preference StopWith(IUnit unit) => new Preference(unit, false);
        }

        /// <summary>
        /// Gets the preferred unit between two candidates, or indicates that the ambiguity cannot be resolved.
        /// </summary>
        /// <param name="s">The (trimmed) text of the unit that is ambiguous.</param>
        /// <param name="a">The first candidate unit or null on the first pass.</param>
        /// <param name="b">The second candidate unit.</param>
        /// <returns>The preferred unit, or indicates that the ambiguity cannot be resolved.</returns>
        public abstract Preference GetPreferredUnit(string s, IUnit? a, IUnit b);

        internal static AmbiguousUnitException CreateException(string s, IReadOnlyList<IUnit> candidates)
        {
            var descriptions = candidates.Select(c => $"{c.Name} ({c.GetType().Name})");
            return new AmbiguousUnitException($"The unit '{s}' is ambiguous, it can be any of the following: {string.Join(", ", descriptions)}", candidates, s);
        }

        internal static AmbiguousUnitException CreateException(string s, IUnit a, IUnit b)
        {
            var descriptionA = $"{a.Name} ({a.GetType().Name})";
            var descriptionB = $"{b.Name} ({b.GetType().Name})";
            return new AmbiguousUnitException($"The unit '{s}' is ambiguous between {descriptionA} and {descriptionB}", new[] { a, b }, s);
        }

        /// <summary>
        /// Resolves the candidates (in order of preference) of the unit <paramref name="s"/>.
        /// </summary>
        /// <exception cref="AmbiguousUnitException">The resolver does not resolve the ambiguity.</exception>
        internal bool TryResolve<TUnit>(string s, IReadOnlySet<TUnit> candidates, [NotNullWhen(true)] out TUnit? unit)
            where TUnit : class, IUnit
        {
            Preference? preference = null;
            List<IUnit> evaluated = new();
            List<IUnit>? unresolved = null;
            foreach (var candidate in candidates)
            {
                if (unresolved is not null)
                {
                    unresolved.Add(candidate);
                    continue;
                }

                evaluated.Add(candidate);
                IUnit? previous = preference?.Unit;
                preference = GetPreferredUnit(s, previous, candidate);
                if (preference is { Continue: false })
                {
                    if (preference.Value.Unit is null)
                    {
                        unresolved = evaluated;
                        continue;
                    }

                    break;
                }
            }

            if (unresolved is not null)
            {
                throw CreateException(s, unresolved);
            }

            unit = preference?.Unit as TUnit;
            return unit is not null;
        }

        private sealed class FirstMatchResolver : AmbiguousUnitResolver
        {
            public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b)
            {
                return Preference.StopWith(b);
            }
        }

        private sealed class StrictResolver : AmbiguousUnitResolver
        {
            public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b)
            {
                if (a is null)
                {
                    return Preference.For(b);
                }

                // Strict rules: if there are two candidates, the ambiguity cannot be resolved.
                return Preference.None;
            }
        }

        private sealed class PreferMetricResolver : AmbiguousUnitResolver
        {
            public override Preference GetPreferredUnit(string s, IUnit? a, IUnit b)
            {
                if (a is null)
                {
                    return Preference.For(b);
                }

                if (MetricUnitCounter.CountNonMetricUnits(a) > MetricUnitCounter.CountNonMetricUnits(b))
                {
                    return Preference.For(b);
                }

                return Preference.For(a);
            }
        }
    }
}
