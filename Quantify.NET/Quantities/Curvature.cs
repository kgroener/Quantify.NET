using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Curvature is a measure of how sharply a curve bends at a given point, defined as the reciprocal of the radius of the osculating circle at that point.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Curvature : IQuantity<Curvature, double, CurvatureUnit>,
        System.Numerics.IMultiplyOperators<Curvature, Length, Angle>
    {
        /// <summary>
        /// Multiplies a curvature by an arc length resulting in the turning angle in radians (theta = kappa * s).
        /// </summary>
        public static Angle operator *(Curvature left, Length right)
        {
            return Angle.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, AngleUnit.Radian);
        }

        /// <summary>
        /// Multiplies an arc length by a curvature resulting in the turning angle in radians (theta = kappa * s).
        /// </summary>
        public static Angle operator *(Length left, Curvature right) => right * left;

        /// <summary>
        /// Divides an angle by a curvature resulting in the arc length (s = theta / kappa).
        /// </summary>
        public static Length operator /(Angle left, Curvature right)
        {
            var length = Length.Of(left.ConvertTo(AngleUnit.Radian).Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
            if (right.Unit.TryGetComponents(out _, out LengthUnit? lengthUnit))
            {
                return length.ConvertTo(lengthUnit);
            }

            return length;
        }
    }
}
