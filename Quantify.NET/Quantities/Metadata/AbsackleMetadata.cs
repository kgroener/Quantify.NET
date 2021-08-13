using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 6)]
    internal class AbsackleMetadata : KinematicsMetadataBase<Absackle, AbsackleUnit, AbsackleMetadata>
    {
        public AbsackleMetadata() : base(6)
        {
        }

        public override Absackle CreateQuantity(double value, string unit)
        {
            return new Absackle(value, (AbsackleUnit)unit);
        }
    }
}