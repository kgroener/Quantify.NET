using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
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