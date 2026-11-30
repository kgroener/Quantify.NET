using System;
using System.Collections.Generic;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Globalization
{
    /// <summary>
    /// Starts building the name of a composite unit, e.g. <c>UnitName.Of(meter).Per(second, 2)</c> for <c>meter per second squared</c>.
    /// </summary>
    internal static class UnitName
    {
        /// <summary>
        /// Starts with a numerator term, e.g. <c>meter</c> or <c>meter squared</c>.
        /// </summary>
        public static CompositeUnitNameBuilder Of(IUnit unit, int power = 1)
        {
            return new CompositeUnitNameBuilder().And(unit, power);
        }

        /// <summary>
        /// Starts with a cubed numerator term written with a prefix, e.g. <c>cubic meter</c>.
        /// </summary>
        public static CompositeUnitNameBuilder Cubic(IUnit unit)
        {
            return new CompositeUnitNameBuilder().Add(unit, 3, false, UnitNamePowerStyle.Prefix);
        }

        /// <summary>
        /// Starts without numerator, e.g. <c>per second</c>.
        /// </summary>
        public static CompositeUnitNameBuilder Per(IUnit unit, int power = 1)
        {
            return new CompositeUnitNameBuilder().Per(unit, power);
        }
    }

    /// <summary>
    /// Builds a <see cref="CompositeUnitName"/> together with its English name.
    /// </summary>
    internal sealed class CompositeUnitNameBuilder
    {
        private readonly List<UnitNameTerm> _terms = new(4);
        private bool _isDenominator;

        /// <summary>
        /// Adds a term to the current part (numerator, or denominator after <see cref="Per"/>), e.g. <c>meter second</c>.
        /// </summary>
        public CompositeUnitNameBuilder And(IUnit unit, int power = 1)
        {
            return Add(unit, power, false, UnitNamePowerStyle.Suffix);
        }

        /// <summary>
        /// Adds a denominator term introduced by <c>per</c>, e.g. <c>per second</c>.
        /// </summary>
        public CompositeUnitNameBuilder Per(IUnit unit, int power = 1)
        {
            _isDenominator = true;
            return Add(unit, power, true, UnitNamePowerStyle.Suffix);
        }

        /// <summary>
        /// Adds a cubed denominator term written with a prefix, e.g. <c>per cubic meter</c>.
        /// </summary>
        public CompositeUnitNameBuilder PerCubic(IUnit unit)
        {
            _isDenominator = true;
            return Add(unit, 3, true, UnitNamePowerStyle.Prefix);
        }

        internal CompositeUnitNameBuilder Add(IUnit unit, int power, bool startsDenominatorGroup, UnitNamePowerStyle powerStyle)
        {
            ArgumentNullException.ThrowIfNull(unit);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(power);

            _terms.Add(new UnitNameTerm(unit, _isDenominator ? -power : power, _isDenominator && startsDenominatorGroup, powerStyle));
            return this;
        }

        /// <summary>
        /// Creates the unit using the culture-independent (English) name and attaches the name structure to it.
        /// </summary>
        public TUnit Build<TUnit>(Func<string, TUnit> create)
            where TUnit : IUnit
        {
            var parts = new CompositeUnitName(_terms.ToArray());
            var unit = create(DefaultUnitNameLocalizer.Invariant.ComposeName(parts));
            unit.InitializeNameParts(parts);
            return unit;
        }
    }
}
