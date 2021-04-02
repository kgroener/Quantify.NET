using Quantify.NET.Attributes;
using Quantify.NET.Quantities;

//[UnitDefinition(typeof(Velocity), "c", "speed of light", 299792458)]

namespace Quantify.NET.Metadata.Mechanics.Kinematics
{
    [UnitDefinition("mph", "mile per hour", Alias = "mi.h^-1")]
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -1)]
    internal class VelocityMetadata : KinematicsMetadataBase<Velocity, VelocityUnit, VelocityMetadata>
    {
        public VelocityMetadata() : base(-1)
        {
        }

        public override Velocity CreateQuantity(double value, string unit)
        {
            return new Velocity(value, (VelocityUnit)unit);
        }
    }
}