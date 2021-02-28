using Apocalibs.Units.Types.Mechanics.Kinematics;
using Apocalibs.Units.Types.Metadata.Models;
using System.Collections.Generic;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    internal class VelocityMetadata : KinematicsMetadataBase<Velocity, VelocityMetadata>
    {
        public VelocityMetadata() : base(-1)
        {
        }

        protected override void ConfigureUnits(Dictionary<string, UnitDefinition> units)
        {
            units.Add("mph", units["mi.h^-1"]);
            units.Add("c", new UnitDefinition("speed of light", v => v * 299792458, si => si / 299792458));
        }
    }
}