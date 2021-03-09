namespace Apocalibs.Units.Quantities.FluidMechanics
{
    public abstract class FluidConditions
    {
        public abstract Temperature Temperature { get; }
        public abstract Pressure Pressure { get; }
    }
}
