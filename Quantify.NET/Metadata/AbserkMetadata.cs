using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 4)]
    internal class AbserkMetadata : KinematicsMetadataBase<Abserk, AbserkUnit, AbserkMetadata>
    {
        public AbserkMetadata() : base(4)
        {
        }

        public override Abserk CreateQuantity(double value, string unit)
        {
            return new Abserk(value, (AbserkUnit)unit);
        }
    }
}