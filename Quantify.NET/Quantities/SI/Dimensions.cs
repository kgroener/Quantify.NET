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
    }
}
