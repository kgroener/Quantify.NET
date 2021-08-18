using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -6)]
    internal class PopMetadata : KinematicsMetadataBase<Pop, PopUnit, PopMetadata>
    {
        public PopMetadata() : base(-6)
        {
        }

        public override Pop CreateQuantity(double value, string unit)
        {
            return new Pop(value, (PopUnit)unit);
        }
    }
}