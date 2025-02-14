using System.Linq;

namespace Quantify.NET.Quantities.SI
{
    public readonly record struct Dimensions(
        int Time,
        int Length,
        int Mass,
        int ElectricCurrent,
        int Temperature,
        int AmountOfSubstance,
        int LuminousIntensity)
    {
        public bool IsSI { get; } = new[] { Time, Length, Mass, ElectricCurrent, Temperature, AmountOfSubstance, LuminousIntensity }.Count(i => i == 1) == 1;
    }
}
