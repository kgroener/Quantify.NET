using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public abstract record PrefixableUnit<TUnit, TQuantity, TPrefixBuilder> : Unit<TUnit, TQuantity>, IPrefixBuilder<TPrefixBuilder>
        where TQuantity : Quantity<TQuantity, TUnit>, IQuantityMetadata<TQuantity, TUnit>
        where TUnit : Unit<TUnit, TQuantity>, IUnitMetadata<TUnit>
        where TPrefixBuilder : IPrefixedUnitBuilder<TPrefixBuilder>
    {
        protected PrefixableUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static TPrefixBuilder Yotta { get; } = TPrefixBuilder.Create(UnitPrefix.Yotta);

        public static TPrefixBuilder Zetta { get; } = TPrefixBuilder.Create(UnitPrefix.Zetta);

        public static TPrefixBuilder Exa { get; } = TPrefixBuilder.Create(UnitPrefix.Exa);

        public static TPrefixBuilder Peta { get; } = TPrefixBuilder.Create(UnitPrefix.Peta);

        public static TPrefixBuilder Tera { get; } = TPrefixBuilder.Create(UnitPrefix.Tera);

        public static TPrefixBuilder Giga { get; } = TPrefixBuilder.Create(UnitPrefix.Giga);

        public static TPrefixBuilder Mega { get; } = TPrefixBuilder.Create(UnitPrefix.Mega);

        public static TPrefixBuilder Kilo { get; } = TPrefixBuilder.Create(UnitPrefix.Kilo);

        public static TPrefixBuilder Hecto { get; } = TPrefixBuilder.Create(UnitPrefix.Hecto);

        public static TPrefixBuilder Deca { get; } = TPrefixBuilder.Create(UnitPrefix.Deca);

        public static TPrefixBuilder Deci { get; } = TPrefixBuilder.Create(UnitPrefix.Deci);

        public static TPrefixBuilder Centi { get; } = TPrefixBuilder.Create(UnitPrefix.Centi);

        public static TPrefixBuilder Milli { get; } = TPrefixBuilder.Create(UnitPrefix.Milli);

        public static TPrefixBuilder Micro { get; } = TPrefixBuilder.Create(UnitPrefix.Micro);

        public static TPrefixBuilder Nano { get; } = TPrefixBuilder.Create(UnitPrefix.Nano);

        public static TPrefixBuilder Pico { get; } = TPrefixBuilder.Create(UnitPrefix.Pico);

        public static TPrefixBuilder Femto { get; } = TPrefixBuilder.Create(UnitPrefix.Femto);

        public static TPrefixBuilder Atto { get; } = TPrefixBuilder.Create(UnitPrefix.Atto);

        public static TPrefixBuilder Zepto { get; } = TPrefixBuilder.Create(UnitPrefix.Zepto);

        public static TPrefixBuilder Yocto { get; } = TPrefixBuilder.Create(UnitPrefix.Yocto);
    }
}
