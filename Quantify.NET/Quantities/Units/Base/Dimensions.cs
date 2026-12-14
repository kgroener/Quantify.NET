using System;
using System.Runtime.InteropServices;

namespace Quantify.NET.Quantities.Units.Base
{
    /// <summary>
    /// Represents the dimensions of a unit.
    /// </summary>
    [StructLayout(LayoutKind.Explicit)]
    public readonly struct Dimensions : IComparable<Dimensions>, IEquatable<Dimensions>
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Dimensions"/> struct.
        /// </summary>
        /// <param name="time"></param>
        /// <param name="length"></param>
        /// <param name="mass"></param>
        /// <param name="electricCurrent"></param>
        /// <param name="temperature"></param>
        /// <param name="amountOfSubstance"></param>
        /// <param name="luminousIntensity"></param>
        /// <param name="other"></param>
        public Dimensions(
            sbyte time = 0,
            sbyte length = 0,
            sbyte mass = 0,
            sbyte electricCurrent = 0,
            sbyte temperature = 0,
            sbyte amountOfSubstance = 0,
            sbyte luminousIntensity = 0,
            sbyte other = 0)
        {
            Time = time;
            Length = length;
            Mass = mass;
            ElectricCurrent = electricCurrent;
            Temperature = temperature;
            AmountOfSubstance = amountOfSubstance;
            LuminousIntensity = luminousIntensity;
            Other = other;
        }

        /// <summary>
        /// The time dimension.
        /// </summary>
        [FieldOffset(0)]
        public readonly sbyte Time;

        /// <summary>
        /// The length dimension.
        /// </summary>
        [FieldOffset(1)]
        public readonly sbyte Length;

        /// <summary>
        /// The mass dimension.
        /// </summary>
        [FieldOffset(2)]
        public readonly sbyte Mass;

        /// <summary>
        /// The electric current dimension.
        /// </summary>
        [FieldOffset(3)]
        public readonly sbyte ElectricCurrent;

        /// <summary>
        /// The temperature dimension.
        /// </summary>
        [FieldOffset(4)]
        public readonly sbyte Temperature;

        /// <summary>
        /// The amount of substance dimension.
        /// </summary>
        [FieldOffset(5)]
        public readonly sbyte AmountOfSubstance;

        /// <summary>
        /// The luminous intensity dimension.
        /// </summary>
        [FieldOffset(6)]
        public readonly sbyte LuminousIntensity;

        /// <summary>
        /// Other non SI dimension.
        /// </summary>
        [FieldOffset(7)]
        public readonly sbyte Other;

        /// <summary>
        /// The hash code of the dimensions.
        /// </summary>
        [FieldOffset(0)]
        public readonly long Hash;

        /// <summary>
        /// Compares this instance with another <see cref="Dimensions"/> instance and returns an integer that indicates whether this instance precedes, follows, or occurs in the same position in the sort order as the other instance.
        /// More complex dimensions are considered greater than less complex dimensions. If the complexity is equal, the hash codes are compared.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public int CompareTo(Dimensions other)
        {
            int complexity = GetComplexity();
            int otherComplexity = other.GetComplexity();

            if (complexity != otherComplexity)
            {
                return complexity.CompareTo(otherComplexity);
            }

            return Hash.CompareTo(other.Hash);
        }

        /// <summary>
        /// Compares this instance with another <see cref="Dimensions"/> instance and returns a value indicating whether they are equal.
        /// </summary>
        /// <param name="other"></param>
        /// <returns></returns>
        public bool Equals(Dimensions other)
        {
            return Hash == other.Hash;
        }

        internal int GetComplexity()
        {
            int timeComplexity = sbyte.IsNegative(Time) ? -Time + 1 : Time;
            int lengthComplexity = sbyte.IsNegative(Length) ? -Length + 1 : Length;
            int massComplexity = sbyte.IsNegative(Mass) ? -Mass + 1 : Mass;
            int electricCurrentComplexity = sbyte.IsNegative(ElectricCurrent) ? -ElectricCurrent + 1 : ElectricCurrent;
            int temperatureComplexity = sbyte.IsNegative(Temperature) ? -Temperature + 1 : Temperature;
            int amountOfSubstanceComplexity = sbyte.IsNegative(AmountOfSubstance) ? -AmountOfSubstance + 1 : AmountOfSubstance;
            int luminousIntensityComplexity = sbyte.IsNegative(LuminousIntensity) ? -LuminousIntensity + 1 : LuminousIntensity;
            int otherComplexity = sbyte.IsNegative(Other) ? -Other + 1 : Other;

            return timeComplexity + lengthComplexity + massComplexity + electricCurrentComplexity + temperatureComplexity + amountOfSubstanceComplexity + luminousIntensityComplexity + otherComplexity;
        }
    }
}
