using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -2)]
    internal class AccelerationMetadata : KinematicsMetadataBase<Acceleration, AccelerationUnit, AccelerationMetadata>
    {
        public AccelerationMetadata() : base(-2)
        {
        }

        public override Acceleration CreateQuantity(double value, string unit)
        {
            return new Acceleration(value, (AccelerationUnit)unit);
        }
    }
}