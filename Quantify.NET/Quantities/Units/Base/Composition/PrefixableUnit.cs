using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using Quantify.NET.Quantities.Units.Base.Contracts;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2260:Use correct type parameter", Justification = "It is a false positive, TUnit is still itself")]
    public abstract record PrefixableUnit<TUnit, TQuantity, TPrefixBuilder, TPrefixableUnits> : Unit<TUnit, TQuantity>, IPrefixBuilder<TPrefixBuilder, TPrefixableUnits>
        where TQuantity : Quantity<TQuantity, TUnit>, IQuantityMetadata<TQuantity, TUnit>
        where TUnit : Unit<TUnit, TQuantity>, IUnitMetadata<TUnit>
        where TPrefixBuilder : IPrefixedUnitBuilder<TPrefixBuilder, TPrefixableUnits>, TPrefixableUnits
    {
        protected PrefixableUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        protected PrefixableUnit(string abbreviation, string name, Func<double, double> conversionToSI, Func<double, double> conversionFromSI) : base(abbreviation, name, conversionToSI, conversionFromSI)
        {
        }

        public static TPrefixableUnits Yotta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Yotta);

        public static TPrefixableUnits Zetta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Zetta);

        public static TPrefixableUnits Exa { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Exa);

        public static TPrefixableUnits Peta { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Peta);

        public static TPrefixableUnits Tera { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Tera);

        public static TPrefixableUnits Giga { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Giga);

        public static TPrefixableUnits Mega { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Mega);

        public static TPrefixableUnits Kilo { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Kilo);

        public static TPrefixableUnits Hecto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Hecto);

        public static TPrefixableUnits Deca { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Deca);

        public static TPrefixableUnits Deci { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Deci);

        public static TPrefixableUnits Centi { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Centi);

        public static TPrefixableUnits Milli { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Milli);

        public static TPrefixableUnits Micro { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Micro);

        public static TPrefixableUnits Nano { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Nano);

        public static TPrefixableUnits Pico { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Pico);

        public static TPrefixableUnits Femto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Femto);

        public static TPrefixableUnits Atto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Atto);

        public static TPrefixableUnits Zepto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Zepto);

        public static TPrefixableUnits Yocto { get; } = TPrefixBuilder.Create(MetricUnitPrefix.Yocto);
    }
}
