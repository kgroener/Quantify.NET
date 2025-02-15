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
        public bool IsSI => Time == 1 ^ Length == 1 ^ Mass == 1 ^ ElectricCurrent == 1 ^ Temperature == 1 ^ AmountOfSubstance == 1 ^ LuminousIntensity == 1;
    }
}
