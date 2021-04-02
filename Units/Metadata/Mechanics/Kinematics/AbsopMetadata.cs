using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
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