using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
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