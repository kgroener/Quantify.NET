using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Mechanics
{
    internal class ForceMetadata : QuantityMetadataBase<Force, ForceUnit, ForceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass*c.Acceleration
        };

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = 1, Time = -2 };

        public override string SI => "N";

        //protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        //{
        //    var units = Mass.Metadata.Units.SelectMany(m => Acceleration.Metadata.Units.Select(a => new { Mass = m, Acceleration = a }))
        //        .ToDictionary(
        //            u => $"{u.Mass.Key}.{u.Acceleration.Key}",
        //            u => new Lazy<UnitDefinition>(() => new UnitDefinition(
        //                $"{u.Mass.Value.Value.FullName} {u.Acceleration.Value.Value.FullName}",
        //                u.Mass.Value.Value.FactorToSI * u.Acceleration.Value.Value.FactorToSI,
        //                flags: u.Mass.Value.Value.Flags | u.Acceleration.Value.Value.Flags | UnitMetadataFlags.IsComposedOfMultipleBaseUnits)));

        //    units.Add("N", new Lazy<UnitDefinition>(() => new UnitDefinition("newton", 1, flags: UnitMetadataFlags.SI)));
        //    units.Add("dyn", new Lazy<UnitDefinition>(() => new UnitDefinition("dyne", 1E-5)));
        //    units.Add("lbf", new Lazy<UnitDefinition>(() => new UnitDefinition("pound-force", 4.4482216, flags: UnitMetadataFlags.Imperial)));
        //    units.Add("pdl", new Lazy<UnitDefinition>(() => new UnitDefinition("poundal", 1 / 7.2330, flags: UnitMetadataFlags.Imperial)));
        //    units.Add("kp", new Lazy<UnitDefinition>(() => new UnitDefinition("kilopond", 9.80665, flags: UnitMetadataFlags.NoPrefixAllowed)));
        //    units.Add("kip", new Lazy<UnitDefinition>(() => new UnitDefinition("kip", 4448.2216, flags: UnitMetadataFlags.NoPrefixAllowed)));
        //    units.Add("sn", new Lazy<UnitDefinition>(() => new UnitDefinition("sthène", 1000, flags: UnitMetadataFlags.NoPrefixAllowed)));
        //    units.Add("gf", new Lazy<UnitDefinition>(() => new UnitDefinition("gram-force", 0.00980665, flags: UnitMetadataFlags.NoPrefixAllowed)));

        //    return units;
        //}
    }
}