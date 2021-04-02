using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), -6)]
    internal class PopMetadata : KinematicsMetadataBase<Pop, PopUnit, PopMetadata>
    {
        public PopMetadata() : base(-6)
        {
        }

        public override Pop CreateQuantity(double value, string unit)
        {
            return new Pop(value, (PopUnit)unit);
        }
    }
}