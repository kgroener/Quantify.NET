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
    }
}