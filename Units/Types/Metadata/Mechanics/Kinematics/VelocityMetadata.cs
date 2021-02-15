using System.Collections.Generic;
using Apocalibs.Units.Types.Metadata.Models;

namespace Apocalibs.Units.Types.Metadata.Mechanics.Kinematics
{
    internal class VelocityMetadata : KinematicsMetadataBase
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