using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities.Mechanics.Kinematics;

[assembly: UnitDefinition(typeof(Velocity), "mph", "mi.h^-1")]
[assembly: UnitDefinition(typeof(Velocity), "c", "speed of light", 299792458)]

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    internal class VelocityMetadata : KinematicsMetadataBase<Velocity, VelocityMetadata>
    {
        public VelocityMetadata() : base(-1)
        {
        }
    }
}