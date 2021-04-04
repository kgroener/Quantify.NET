using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -3)]
    internal class JerkMetadata : KinematicsMetadataBase<Jerk, JerkUnit, JerkMetadata>
    {
        public JerkMetadata() : base(-3)
        {
        }

        public override Jerk CreateQuantity(double value, string unit)
        {
            return new Jerk(value, (JerkUnit)unit);
        }
    }
}