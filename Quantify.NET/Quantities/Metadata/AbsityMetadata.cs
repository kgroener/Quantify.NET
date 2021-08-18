using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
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