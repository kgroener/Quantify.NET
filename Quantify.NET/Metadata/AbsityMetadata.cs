using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 2)]
    internal class AbsityMetadata : KinematicsMetadataBase<Absity, AbsityUnit, AbsityMetadata>
    {
        public AbsityMetadata() : base(2)
        {
        }

        public override Absity CreateQuantity(double value, string unit)
        {
            return new Absity(value, (AbsityUnit)unit);
        }
    }
}