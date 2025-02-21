using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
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

        public static TPrefixableUnits Yotta { get; } = TPrefixBuilder.Create(UnitPrefix.Yotta);

        public static TPrefixableUnits Zetta { get; } = TPrefixBuilder.Create(UnitPrefix.Zetta);

        public static TPrefixableUnits Exa { get; } = TPrefixBuilder.Create(UnitPrefix.Exa);

        public static TPrefixableUnits Peta { get; } = TPrefixBuilder.Create(UnitPrefix.Peta);

        public static TPrefixableUnits Tera { get; } = TPrefixBuilder.Create(UnitPrefix.Tera);

        public static TPrefixableUnits Giga { get; } = TPrefixBuilder.Create(UnitPrefix.Giga);

        public static TPrefixableUnits Mega { get; } = TPrefixBuilder.Create(UnitPrefix.Mega);

        public static TPrefixableUnits Kilo { get; } = TPrefixBuilder.Create(UnitPrefix.Kilo);

        public static TPrefixableUnits Hecto { get; } = TPrefixBuilder.Create(UnitPrefix.Hecto);

        public static TPrefixableUnits Deca { get; } = TPrefixBuilder.Create(UnitPrefix.Deca);

        public static TPrefixableUnits Deci { get; } = TPrefixBuilder.Create(UnitPrefix.Deci);

        public static TPrefixableUnits Centi { get; } = TPrefixBuilder.Create(UnitPrefix.Centi);

        public static TPrefixableUnits Milli { get; } = TPrefixBuilder.Create(UnitPrefix.Milli);

        public static TPrefixableUnits Micro { get; } = TPrefixBuilder.Create(UnitPrefix.Micro);

        public static TPrefixableUnits Nano { get; } = TPrefixBuilder.Create(UnitPrefix.Nano);

        public static TPrefixableUnits Pico { get; } = TPrefixBuilder.Create(UnitPrefix.Pico);

        public static TPrefixableUnits Femto { get; } = TPrefixBuilder.Create(UnitPrefix.Femto);

        public static TPrefixableUnits Atto { get; } = TPrefixBuilder.Create(UnitPrefix.Atto);

        public static TPrefixableUnits Zepto { get; } = TPrefixBuilder.Create(UnitPrefix.Zepto);

        public static TPrefixableUnits Yocto { get; } = TPrefixBuilder.Create(UnitPrefix.Yocto);
    }
}
