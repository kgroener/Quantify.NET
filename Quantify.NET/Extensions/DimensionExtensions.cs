using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="Dimensions"/>.
    /// </summary>
    public static class DimensionExtensions
    {
        /// <summary>
        /// Determines if the dimensions are a base SI unit.
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static bool IsSI(this Dimensions d)
        {
            if (d.Hash == 0 || d.Other != 0)
            {
                return false;
            }

            return (d.Hash & (d.Hash - 1)) == 0;
            //int baseDimensions = 0;
            //baseDimensions += d.Time == 1 ? 1 : d.Time == 0 ? 0 : 2;
            //baseDimensions += d.Length == 1 ? 1 : d.Length == 0 ? 0 : 2;
            //baseDimensions += d.Mass == 1 ? 1 : d.Mass == 0 ? 0 : 2;
            //baseDimensions += d.ElectricCurrent == 1 ? 1 : d.ElectricCurrent == 0 ? 0 : 2;
            //baseDimensions += d.Temperature == 1 ? 1 : d.Temperature == 0 ? 0 : 2;
            //baseDimensions += d.AmountOfSubstance == 1 ? 1 : d.AmountOfSubstance == 0 ? 0 : 2;
            //baseDimensions += d.LuminousIntensity == 1 ? 1 : d.LuminousIntensity == 0 ? 0 : 2;

            //return d.Other == 0 && baseDimensions == 1;
        }
    }
}
