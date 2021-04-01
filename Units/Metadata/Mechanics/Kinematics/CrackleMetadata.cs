using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -5)]
    internal class CrackleMetadata : KinematicsMetadataBase<Crackle, CrackleUnit, CrackleMetadata>
    {
        public CrackleMetadata() : base(-5)
        {
        }

        public override Crackle CreateQuantity(double value, string unit)
        {
            return new Crackle(value, (CrackleUnit)unit);
        }
    }
}