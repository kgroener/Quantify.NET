using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("c", "speed of light", Factor = 299792458)]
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