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
        //        u => new Lazy<UnitDefinition>(() => new UnitDefinition($"{u.Value.Value.FullName} ({_offset.FullName})",
        //            u.Value.Value.FactorToSI,
        //            //_offset.Value.AsUnit(u.Key),
        //            //-_offset.Value.AsSI(),
        //            flags: u.Value.Value.Flags)));
        //}
    }

    [UnitDefinition("\"H2O", "inch water", Alias = "inH2O")]
    [UnitDefinition("inAq", "inch water", Alias = "inH2O")]
    [UnitDefinition("\"Hg", "inch mercury", Alias = "inHg")]
    internal class PressureMetadata : QuantityMetadataBase<Pressure, PressureUnit, PressureMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force / c.Area,
            (c) => c.Mass / (c.Length * (c.Time^2)),
        };

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = -1, Time = 2 };

        public override string SI => "Pa";

        private Lazy<UnitDefinition> CreatePressureUnitMetadataFromForceAndArea(UnitDefinition force, UnitDefinition length)
        {
            return new Lazy<UnitDefinition>(() => new UnitDefinition($"{force.FullName} per {length.FullName} squared",
                force.FactorToSI / Math.Pow(length.FactorToSI, 2),
                flags: UnitMetadataFlags.IsComposedOfMultipleBaseUnits | force.Flags | length.Flags));
        }

        //protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        //{
        //    var units = Force.Metadata.Units.SelectMany(f => Length.Metadata.Units.Select(l => new { Force = f, Length = l }))
        //        .ToDictionary(
        //            v => $"{v.Force.Key}.{v.Length.Key}^-2",
        //            v => CreatePressureUnitMetadataFromForceAndArea(v.Force.Value.Value, v.Length.Value.Value));

        //    //var massPerAccelerationUnits = Mass.Metadata.Units.Zip(Acceleration.Metadata.Units, (m, a) => new { Mass = m, Acceleration = a })
        //    //    .ToDictionary(
        //    //        v => $"{v.Mass.Key}/{v.Acceleration.Key}",
        //    //        v => CreatePressureUnitMetadataFromMassAndAcceleration(v.Mass.Value, v.Acceleration.Value));

        //    units.Add("Pa", new Lazy<UnitDefinition>(() => new UnitDefinition("pascal", 1, flags: UnitMetadataFlags.SI)));
        //    units.Add("bar", new Lazy<UnitDefinition>(() => new UnitDefinition("bar", 1E5)));
        //    units.Add("psi", new Lazy<UnitDefinition>(() => new UnitDefinition("pound per square inch", 6894.7572932, flags: UnitMetadataFlags.Imperial)));
        //    units.Add("atm", new Lazy<UnitDefinition>(() => new UnitDefinition("atmosphere", 101325.0, flags: UnitMetadataFlags.NoPrefixAllowed)));
        //    units.Add("Torr", new Lazy<UnitDefinition>(() => new UnitDefinition("torr", 101325.0 / 760.0, flags: UnitMetadataFlags.NoPrefixAllowed)));
        //    units.Add("mH2O", new Lazy<UnitDefinition>(() => new UnitDefinition("meter water", 9806.38)));
        //    units.Add("inH2O", new Lazy<UnitDefinition>(() => new UnitDefinition("inch water", 249.08890833333, flags: UnitMetadataFlags.Imperial)));
        //    units.Add("ftH2O", new Lazy<UnitDefinition>(() => new UnitDefinition("foot water", 2989.0669, flags: UnitMetadataFlags.Imperial)));
        //    units.Add("mHg", new Lazy<UnitDefinition>(() => new UnitDefinition("meter mercury", 101325.0 / 0.760)));
        //    units.Add("inHg", new Lazy<UnitDefinition>(() => new UnitDefinition("inch mercury", 3386.3886666667, flags: UnitMetadataFlags.Imperial)));

        //    return units;
        //}
    }
}