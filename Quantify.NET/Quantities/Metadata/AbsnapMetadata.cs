using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 5)]
    internal class AbsnapMetadata : KinematicsMetadataBase<Absnap, AbsnapUnit, AbsnapMetadata>
    {
        public AbsnapMetadata() : base(5)
        {
        }

        public override Absnap CreateQuantity(double value, string unit)
        {
            return new Absnap(value, (AbsnapUnit)unit);
        }
    }
}