using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.Offsets.Contract;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

//using Apocalibs.Units.Models;

namespace Apocalibs.Units.Metadata.Mechanics.Pressures
{
    internal class PressureMetadata<TOffset> : QuantityMetadataBase<Pressure<TOffset>, PressureUnit<TOffset>, PressureMetadata<TOffset>> where TOffset : IPressureOffset, new()
    {
        private readonly TOffset _offset;

        public PressureMetadata()
        {
            _offset = new TOffset();
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force / c.Area,
            (c) => c.Mass / (c.Length * (c.Time^2)),
        };

        public override SIDimensions Dimensions => Pressure.Metadata.Dimensions;

        public override string SI => $"{Pressure.Metadata.SI} {_offset.Postfix}";

        //protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        //{
        //    return Pressure.Metadata.Units.ToDictionary(
        //        u => $"{u.Key} {_offset.Postfix}",
        //        u => $"{u.Value.Value.FullName} ({_offset.FullName})",
        //            u.Value.Value.FactorToSI,
        //            //_offset.Value.AsUnit(u.Key),
        //            //-_offset.Value.AsSI(),
        //            flags: u.Value.Value.Flags)));
        //}
    }

    [UnitDefinition("Pa", "pascal", AllowPrefixes = true)]
    [UnitDefinition("bar", "bar", Factor = 1E5, AllowPrefixes = true)]
    [UnitDefinition("psi", "pound per square inch", Factor = 6894.7572932)]
    [UnitDefinition("atm", "atmosphere", Factor = 101325.0)]
    [UnitDefinition("Torr", "torr", Factor = 101325.0 / 760.0)]
    [UnitDefinition("mH2O", "meter water", Factor = 9806.38, AllowPrefixes = true)]
    [UnitDefinition("inH2O", "inch water", Factor = 249.08890833333)]
    [UnitDefinition("ftH2O", "foot water", Factor = 2989.0669)]
    [UnitDefinition("mHg", "meter mercury", Factor = 101325.0 / 0.760, AllowPrefixes = true)]
    [UnitDefinition("inHg", "inch mercury", Factor = 3386.3886666667)]
    [UnitDefinition("\"H2O", "inch water", Alias = "inH2O")]
    [UnitDefinition("inAq", "inch water", Alias = "inH2O")]
    [UnitDefinition("\"Hg", "inch mercury", Alias = "inHg")]
    [UnitDefinitionFromComposition(typeof(Force), 1, typeof(Area), -1)]
    internal class PressureMetadata : QuantityMetadataBase<Pressure, PressureUnit, PressureMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force / c.Area,
            (c) => c.Mass / (c.Length * (c.Time^2)),
        };

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = -1, Time = 2 };

        public override string SI => "Pa";
    }
}