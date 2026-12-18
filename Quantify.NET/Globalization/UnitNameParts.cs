using System;
using System.Collections.Generic;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// Describes how the name of a unit is built, so it can be rendered in other languages.
    /// </summary>
    /// <remarks>
    /// A unit name is either a <see cref="SimpleUnitName"/> (a declared or custom unit), a <see cref="PrefixedUnitName"/>
    /// (a prefix applied to another unit, e.g. <c>kilo</c> + <c>meter</c>), a <see cref="CompositeUnitName"/>
    /// (a combination of other units raised to a power, e.g. <c>meter per second squared</c>) or a <see cref="ConditionsUnitName"/>
    /// (another unit at reference conditions, e.g. <c>normal</c> + <c>cubic meter</c>).
    /// </remarks>
    public abstract class UnitNameParts
    {
        private protected UnitNameParts()
        {
        }
    }

    /// <summary>
    /// The name of a declared or custom unit, e.g. <c>meter</c>.
    /// </summary>
    public sealed class SimpleUnitName : UnitNameParts
    {
        internal SimpleUnitName(string? key, string name)
        {
            Key = key;
            Name = name;
        }

        /// <summary>
        /// The stable key identifying a declared unit, formatted as <c>{UnitType}.{Property}</c>
        /// (e.g. <c>LengthUnit.Meter</c>), or <c>{UnitType}.{Property}@{AliasAbbreviation}</c> for named aliases.
        /// <see langword="null"/> for custom units.
        /// </summary>
        public string? Key { get; }

        /// <summary>
        /// The default (English) name of the unit.
        /// </summary>
        public string Name { get; }
    }

    /// <summary>
    /// The name of a unit built by applying a prefix to another unit, e.g. <c>kilo</c> + <c>meter</c> or <c>kibi</c> + <c>byte</c>.
    /// </summary>
    public sealed class PrefixedUnitName : UnitNameParts
    {
        internal PrefixedUnitName(string prefix, IUnit unit)
        {
            Prefix = prefix;
            Unit = unit;
        }

        /// <summary>
        /// The (English) name of the metric or binary prefix, e.g. <c>kilo</c> or <c>kibi</c>.
        /// </summary>
        public string Prefix { get; }

        /// <summary>
        /// The unit the prefix is applied to.
        /// </summary>
        public IUnit Unit { get; }
    }

    /// <summary>
    /// The name of a unit at reference conditions, e.g. <c>normal</c> + <c>cubic meter</c>.
    /// </summary>
    public sealed class ConditionsUnitName : UnitNameParts
    {
        internal ConditionsUnitName(string conditions, IUnit unit)
        {
            Conditions = conditions;
            Unit = unit;
        }

        /// <summary>
        /// The (English) name of the conditions, e.g. <c>normal</c> or <c>standard</c>.
        /// </summary>
        public string Conditions { get; }

        /// <summary>
        /// The unit without conditions, e.g. <c>cubic meter</c>.
        /// </summary>
        public IUnit Unit { get; }
    }

    /// <summary>
    /// The name of a unit composed of other units, e.g. <c>meter per second squared</c>.
    /// </summary>
    public sealed class CompositeUnitName : UnitNameParts
    {
        internal CompositeUnitName(UnitNameTerm[] terms)
        {
            Terms = Array.AsReadOnly(terms);
        }

        /// <summary>
        /// The terms in written order; numerator terms come first, followed by the denominator terms (negative powers).
        /// </summary>
        public IReadOnlyList<UnitNameTerm> Terms { get; }
    }

    /// <summary>
    /// How the power of a term in a composite unit name is written.
    /// </summary>
    public enum UnitNamePowerStyle
    {
        /// <summary>
        /// The power follows the unit, e.g. <c>meter squared</c>.
        /// </summary>
        Suffix,

        /// <summary>
        /// The power precedes the unit, e.g. <c>cubic meter</c>.
        /// </summary>
        Prefix
    }

    /// <summary>
    /// A unit raised to a power within a <see cref="CompositeUnitName"/>.
    /// </summary>
    public sealed class UnitNameTerm
    {
        internal UnitNameTerm(IUnit unit, int power, bool startsDenominatorGroup, UnitNamePowerStyle powerStyle)
        {
            Unit = unit;
            Power = power;
            StartsDenominatorGroup = startsDenominatorGroup;
            PowerStyle = powerStyle;
        }

        /// <summary>
        /// The unit of the term.
        /// </summary>
        public IUnit Unit { get; }

        /// <summary>
        /// The power of the term; negative for terms in the denominator.
        /// </summary>
        public int Power { get; }

        /// <summary>
        /// Whether this denominator term is introduced by its own <c>per</c>, e.g. the first denominator term, or
        /// <c>second</c> in <c>meter per kilogram per second</c> (as opposed to <c>meter per kilogram second</c>).
        /// </summary>
        public bool StartsDenominatorGroup { get; }

        /// <summary>
        /// How the power of the term is written.
        /// </summary>
        public UnitNamePowerStyle PowerStyle { get; }
    }
}
