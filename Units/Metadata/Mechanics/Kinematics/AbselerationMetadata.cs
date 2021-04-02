using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 3)]
    internal class AbselerationMetadata : KinematicsMetadataBase<Abseleration, AbselerationUnit, AbselerationMetadata>
    {
        public AbselerationMetadata() : base(3)
        {
        }

        public override Abseleration CreateQuantity(double value, string unit)
        {
            return new Abseleration(value, (AbselerationUnit)unit);
        }
    }
}