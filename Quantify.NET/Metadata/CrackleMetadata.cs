using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -5)]
    internal class CrackleMetadata : KinematicsMetadataBase<Crackle, CrackleUnit, CrackleMetadata>
    {
        public CrackleMetadata() : base(-5)
        {
        }

        public override Crackle CreateQuantity(double value, string unit)
        {
            return new Crackle(value, (CrackleUnit)unit);
        }
    }
}