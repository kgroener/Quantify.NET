using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassUnit : PrefixableUnit<MassUnit, Mass, MassFlowUnitBuilder>, IUnitMetadata<MassUnit>
    {
        /// <inheritdoc />
        public MassUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static MassUnit Gram { get; } = new("g", "gram", 0.001d, true);
        public static MassUnit Ton { get; } = new("t", "ton", 1000d, true);
        public static MassUnit Pound { get; } = new("lb", "pound", 0.45359237, false);
        public static MassUnit Ounce { get; } = new("oz", "ounce", 0.02834952, false);

        public static MassUnit BaseUnit { get; } = Kilo.Gram;

        public static MassUnit[] Units { get; } = GenerateUnits();

        /// <inheritdoc />
        protected override MassUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new MassUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        public static new MassUnit Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse(string s, IFormatProvider provider, out MassUnit result)
        {
            return TryParseInternal(s, provider, out result);
        }

        public sealed class MassUnitBuilder : IPrefixedUnitBuilder<MassUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private MassUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public MassUnit Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            public static MassUnitBuilder Create(UnitPrefix prefix)
            {
                return new MassUnitBuilder(prefix);
            }
        }
    }
}
