using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -4)]
    internal class SnapMetadata : KinematicsMetadataBase<Snap, SnapUnit, SnapMetadata>
    {
        public SnapMetadata() : base(-4)
        {
        }
    }
}