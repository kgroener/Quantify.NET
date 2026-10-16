using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Magnetization is the vector field that expresses the density of permanent or induced magnetic dipole moments in a magnetic material.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Magnetization : IQuantity<Magnetization, double, MagnetizationUnit>,
        IMultiplyOperators<Magnetization, Volume, MagneticMoment>
    {

        /// <summary>
        /// Multiplies a magnetization by a volume resulting in magnetic moment (m = M*V).
        /// </summary>
        public static MagneticMoment operator *(Magnetization left, Volume right)
        {
            return MagneticMoment.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticMomentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a magnetization resulting in magnetic moment (m = V*M).
        /// </summary>
        public static MagneticMoment operator *(Volume left, Magnetization right)
        {
            return MagneticMoment.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticMomentUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Magnetization is the vector field that expresses the density of permanent or induced magnetic dipole moments in a magnetic material.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Magnetization<TValue> : IQuantity<Magnetization<TValue>, TValue, MagnetizationUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies a magnetization by a volume resulting in magnetic moment (m = M*V).
        /// </summary>
        public static MagneticMoment<TValue> operator *(Magnetization<TValue> left, Volume<TValue> right)
        {
            return MagneticMoment<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticMomentUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a magnetization resulting in magnetic moment (m = V*M).
        /// </summary>
        public static MagneticMoment<TValue> operator *(Volume<TValue> left, Magnetization<TValue> right)
        {
            return MagneticMoment<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MagneticMomentUnit.BaseUnit);
        }
    }
}