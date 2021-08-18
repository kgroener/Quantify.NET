using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 1)]
    internal class AbsementMetadata : KinematicsMetadataBase<Absement, AbsementUnit, AbsementMetadata>
    {
        public AbsementMetadata() : base(1)
        {
        }

        public override Absement CreateQuantity(double value, string unit)
        {
            return new Absement(value, (AbsementUnit)unit);
        }
    }
}