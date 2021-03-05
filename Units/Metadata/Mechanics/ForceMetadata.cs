using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Mechanics
{
    internal class ForceMetadata : QuantityMetadataBase<Force, ForceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass*c.Acceleration
        };

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = 1, Time = -2 };

        public override string SI => "N";

        private double ConvertFromSI(double si, UnitDefinition mass, UnitDefinition acceleration)
        {
            var massPart = mass.ConvertFromSI(si);
            var accelerationPart = acceleration.ConvertFromSI(1);

            return massPart * accelerationPart;
        }

        private double ConvertToSI(double d, UnitDefinition mass, UnitDefinition acceleration)
        {
            var massPart = mass.ConvertToSI(d);
            var accelerationPart = acceleration.ConvertToSI(1);

            return massPart * accelerationPart;
        }

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            var units = Mass.Metadata.Units.SelectMany(m => Acceleration.Metadata.Units.Select(a => new { Mass = m, Acceleration = a }))
                .ToDictionary(
                    u => $"{u.Mass.Key}.{u.Acceleration.Key}",
                    u => new Lazy<UnitDefinition>(() => new UnitDefinition(
                        $"{u.Mass.Value.Value.FullName} {u.Acceleration.Value.Value.FullName}",
                        v => ConvertToSI(v, u.Mass.Value.Value, u.Acceleration.Value.Value),
                        si => ConvertFromSI(si, u.Mass.Value.Value, u.Acceleration.Value.Value),
                        u.Mass.Value.Value.Flags | u.Acceleration.Value.Value.Flags | UnitMetadataFlags.IsComposedOfMultipleBaseUnits)));

            units.Add("N", new Lazy<UnitDefinition>(() => new UnitDefinition("newton", v => v, si => si, UnitMetadataFlags.SI)));
            units.Add("dyn", new Lazy<UnitDefinition>(() => new UnitDefinition("dyne", v => v * 1E-5, si => si / 1E-5)));
            units.Add("lbf", new Lazy<UnitDefinition>(() => new UnitDefinition("pound-force", v => v * 4.4482216, si => si / 4.4482216, UnitMetadataFlags.Imperial)));
            units.Add("pdl", new Lazy<UnitDefinition>(() => new UnitDefinition("poundal", v => v / 7.2330, si => si * 7.2330, UnitMetadataFlags.Imperial)));
            units.Add("kp", new Lazy<UnitDefinition>(() => new UnitDefinition("kilopond", v => v * 9.80665, si => si / 9.80665, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("kip", new Lazy<UnitDefinition>(() => new UnitDefinition("kip", v => v * 4448.2216, si => si / 4448.2216, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("sn", new Lazy<UnitDefinition>(() => new UnitDefinition("sthène", v => v * 1000, si => si / 1000, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("gf", new Lazy<UnitDefinition>(() => new UnitDefinition("gram-force", v => v * 0.00980665, si => si / 0.00980665, UnitMetadataFlags.NoPrefixAllowed)));

            return units;
        }
    }
}