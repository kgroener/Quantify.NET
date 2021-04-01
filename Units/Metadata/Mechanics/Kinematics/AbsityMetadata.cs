using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 2)]
    internal class AbsityMetadata : KinematicsMetadataBase<Absity, AbsityUnit, AbsityMetadata>
    {
        public AbsityMetadata() : base(2)
        {
        }

        public override Absity CreateQuantity(double value, string unit)
        {
            return new Absity(value, (AbsityUnit)unit);
        }
    }
}