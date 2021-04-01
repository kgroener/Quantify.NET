using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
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