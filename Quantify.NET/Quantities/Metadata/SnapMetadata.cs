using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -4)]
    internal class SnapMetadata : KinematicsMetadataBase<Snap, SnapUnit, SnapMetadata>
    {
        public SnapMetadata() : base(-4)
        {
        }

        public override Snap CreateQuantity(double value, string unit)
        {
            return new Snap(value, (SnapUnit)unit);
        }
    }
}