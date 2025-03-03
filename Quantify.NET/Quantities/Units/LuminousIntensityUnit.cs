using System;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using static Quantify.NET.Quantities.Units.LuminousIntensityUnit;

namespace Quantify.NET.Quantities.Units
{
    public sealed record LuminousIntensityUnit : PrefixableUnit<LuminousIntensityUnit, CompositeUnitBuilder<None, LuminousIntensityUnit>, IPrefixableLuminousIntensityUnits<LuminousIntensityUnit>>,
        IUnitMetadata<LuminousIntensityUnit>
    {
        private LuminousIntensityUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
            
        }

        private LuminousIntensityUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(
            abbreviation,
            name,
            conversionToSI,
            conversionFromSI)
        {
        }

        protected override LuminousIntensityUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new LuminousIntensityUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        /// <inheritdoc />
        protected override LuminousIntensityUnit Create(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI)
        {
            return new LuminousIntensityUnit(abbreviation, name, conversionToSI, conversionFromSI);
        }

        /// <summary>
        ///     The candela (cd) is the base unit of luminous intensity in the International System of Units (SI).
        /// </summary>
        public static LuminousIntensityUnit Candela { get; } = new("cd", "candela", 1, true);
        
        /// <summary>
        /// The candelpower (cp) is a unit of luminous intensity that is equal to 0.981 candela. In general modern use, a candlepower often equates directly (1:1) to the number of candelas, if this is required, use candela instead.
        /// </summary>
        public static LuminousIntensityUnit Candlepower { get; } = new("cp", "candlepower", 0.981, true);

        /// <summary>
        /// The hefnerkerze (HK) is a unit of luminous intensity that is (approximately) equal to 0.920 candela.
        /// </summary>
        public static LuminousIntensityUnit Hefnerkerze { get; } = new("HK", "hefnekerze", 0.920, true);

        /// <summary>
        /// The base unit of luminous intensity is the candela (cd).
        /// </summary>
        public static LuminousIntensityUnit SIBaseUnit => Candela;
        public static Dimensions Dimensions { get; } = new(luminousIntensity: 1);

        public sealed class CompositeUnitBuilder<TUnitIn, TCompositeUnit> :
            PrefixedCompositeUnitBuilder<LuminousIntensityUnit, IPrefixableLuminousIntensityUnits< TCompositeUnit>>,
            IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableLuminousIntensityUnits< TCompositeUnit>>,
            ICompositeUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, TUnitIn, LuminousIntensityUnit>,
            IPrefixableLuminousIntensityUnits< TCompositeUnit>
            where TCompositeUnit : ICompositeUnit<TUnitIn, LuminousIntensityUnit>
            where TUnitIn : IUnitMetadata<TUnitIn>
        {
            private readonly TUnitIn _precedingUnit;
            private MetricUnitPrefix _prefix = MetricUnitPrefix.None;
            private CompositeUnitBuilder(TUnitIn precedingUnit)
            {
                _precedingUnit = precedingUnit;
            }
            private CompositeUnitBuilder(MetricUnitPrefix prefix)
            {
                if (typeof(TUnitIn) != typeof(None))
                {
                    throw new InvalidOperationException("Expected a None unit as preceding unit.");
                }

                _precedingUnit = default!;
                _prefix = prefix;
            }

            public TCompositeUnit Candela => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LuminousIntensityUnit.Candela.GetPrefixedUnit(_prefix));
            public TCompositeUnit Candlepower => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LuminousIntensityUnit.Candlepower.GetPrefixedUnit(_prefix));
            public TCompositeUnit Hefnerkerze => (TCompositeUnit)TCompositeUnit.Create(_precedingUnit, LuminousIntensityUnit.Hefnerkerze.GetPrefixedUnit(_prefix));

            public static CompositeUnitBuilder<TUnitIn, TCompositeUnit> Create(TUnitIn precedingUnit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(precedingUnit);
            }

            static IPrefixableLuminousIntensityUnits< TCompositeUnit> IPrefixedUnitBuilder<CompositeUnitBuilder<TUnitIn, TCompositeUnit>, IPrefixableLuminousIntensityUnits< TCompositeUnit>>.Create(
                MetricUnitPrefix prefix)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(prefix);
            }

            public override IPrefixableLuminousIntensityUnits< TCompositeUnit> Create(MetricUnitPrefix prefix)
            {
                _prefix = prefix;
                return this;
            }

            public static implicit operator CompositeUnitBuilder<TUnitIn, TCompositeUnit>(TUnitIn unit)
            {
                return new CompositeUnitBuilder<TUnitIn, TCompositeUnit>(unit);
            }
        }

        public interface IPrefixableLuminousIntensityUnits<out TCompositeUnit>
        {
            TCompositeUnit Candela { get; }
            TCompositeUnit Candlepower { get; }
            TCompositeUnit Hefnerkerze { get; }
        }
    }
}
