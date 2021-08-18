using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 7)]
    internal class AbsopMetadata : KinematicsMetadataBase<Absop, AbsopUnit, AbsopMetadata>
    {
        public AbsopMetadata() : base(7)
        {
        }

        public override Absop CreateQuantity(double value, string unit)
        {
            return new Absop(value, (AbsopUnit)unit);
        }
    }
}