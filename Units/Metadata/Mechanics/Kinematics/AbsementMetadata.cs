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
    }
}