using Apocalibs.Units.Types.Mechanics.Kinematics;
using Apocalibs.Units.Types.Metadata.Contracts;
using Apocalibs.Units.Types.Metadata.Models;
using Apocalibs.Units.Types.SI;
using System.Collections.Generic;
using System.Linq;

namespace Apocalibs.Units.Types.Metadata.Mechanics
{
    internal class ForceMetadata : IUnitMetadata
    {
        public ForceMetadata()
        {
            var units = Mass.Metadata.Units.SelectMany(m => Acceleration.Metadata.Units.Select(a => new { Mass = m, Acceleration = a }))
                .ToDictionary(
                    u => $"{u.Mass.Key}.{u.Acceleration.Key}",
                    u => new UnitDefinition(
                        $"{u.Mass.Value.FullName} times {u.Acceleration.Value.FullName}",
                        v => ConvertToSI(v, u.Mass.Value, u.Acceleration.Value),
                        si => ConvertFromSI(si, u.Mass.Value, u.Acceleration.Value),
                        u.Mass.Value.Flags | u.Acceleration.Value.Flags | UnitMetadataFlags.IsComposedOfMultipleBaseUnits));

            units.Add("N", new UnitDefinition("newton", v => v, si => si, UnitMetadataFlags.SI));
            units.Add("dyn", new UnitDefinition("dyne", v => v * 1E-5, si => si / 1E-5));
            units.Add("lbf", new UnitDefinition("pound-force", v => v * 4.4482216, si => si / 4.4482216, UnitMetadataFlags.Imperial));
            units.Add("pdl", new UnitDefinition("poundal", v => v / 7.2330, si => si * 7.2330, UnitMetadataFlags.Imperial));
            units.Add("kp", new UnitDefinition("kilopond", v => v * 9.80665, si => si / 9.80665, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("kip", new UnitDefinition("kip", v => v * 4448.2216, si => si / 4448.2216, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("sn", new UnitDefinition("sthène", v => v * 1000, si => si / 1000, UnitMetadataFlags.NoPrefixAllowed));
            units.Add("gf", new UnitDefinition("gram-force", v => v * 0.00980665, si => si / 0.00980665, UnitMetadataFlags.NoPrefixAllowed));

            Units = units;
        }

        public SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = 1, Time = -2 };

        public string SI => "N";

        public IReadOnlyDictionary<string, UnitDefinition> Units { get; }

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
    }
}