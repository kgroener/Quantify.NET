using System.Runtime.InteropServices;

namespace Quantify.NET.Quantities.Units.Base
{
    [StructLayout(LayoutKind.Explicit)]
    public readonly struct Dimensions
    {
        public Dimensions(
            sbyte time = 0,
            sbyte length = 0,
            sbyte mass = 0,
            sbyte electricCurrent = 0,
            sbyte temperature = 0,
            sbyte amountOfSubstance = 0,
            sbyte luminousIntensity = 0,
            sbyte ratio = 0)
        {
            Time = time;
            Length = length;
            Mass = mass;
            ElectricCurrent = electricCurrent;
            Temperature = temperature;
            AmountOfSubstance = amountOfSubstance;
            LuminousIntensity = luminousIntensity;
            Ratio = ratio;
        }

        [FieldOffset(0)]
        public readonly sbyte Time;

        [FieldOffset(1)]
        public readonly sbyte Length;

        [FieldOffset(2)]
        public readonly sbyte Mass;

        [FieldOffset(3)]
        public readonly sbyte ElectricCurrent;

        [FieldOffset(4)]
        public readonly sbyte Temperature;

        [FieldOffset(5)]
        public readonly sbyte AmountOfSubstance;

        [FieldOffset(6)]
        public readonly sbyte LuminousIntensity;

        [FieldOffset(7)]
        public readonly sbyte Ratio;

        [FieldOffset(0)]
        public readonly int Hash;

        //public bool IsSI()
        //{
        //    return (Hash & (Hash - 1)) == 0;
        //}
    }
}
