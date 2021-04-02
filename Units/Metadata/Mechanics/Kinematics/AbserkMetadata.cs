using Apocalibs.Units.Attributes;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    [UnitDefinitionFromComposition(typeof(Length), 1, typeof(Time), 4)]
    internal class AbserkMetadata : KinematicsMetadataBase<Abserk, AbserkUnit, AbserkMetadata>
    {
        public AbserkMetadata() : base(4)
        {
        }

        public override Abserk CreateQuantity(double value, string unit)
        {
            return new Abserk(value, (AbserkUnit)unit);
        }
    }
}