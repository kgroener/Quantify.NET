using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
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