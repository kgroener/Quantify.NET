using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Radioactivity is the number of nuclear decays per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Radioactivity : IQuantity<Radioactivity, double, RadioactivityUnit>,
        IMultiplyOperators<Radioactivity, Time, double>
    {

        /// <summary>
        /// Multiplies an activity by a time resulting in the (dimensionless) number of decays for a constant activity (N = A*t).
        /// </summary>
        public static double operator *(Radioactivity left, Time right)
        {
            return left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value;
        }

        /// <summary>
        /// Multiplies a time by an activity resulting in the (dimensionless) number of decays for a constant activity (N = t*A).
        /// </summary>
        public static double operator *(Time left, Radioactivity right)
        {
            return left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value;
        }
    }

    /// <summary>
    /// Radioactivity is the number of nuclear decays per unit of time.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Radioactivity<TValue> : IQuantity<Radioactivity<TValue>, TValue, RadioactivityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {

        /// <summary>
        /// Multiplies an activity by a time resulting in the (dimensionless) number of decays for a constant activity (N = A*t).
        /// </summary>
        public static TValue operator *(Radioactivity<TValue> left, Time<TValue> right)
        {
            return left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value;
        }

        /// <summary>
        /// Multiplies a time by an activity resulting in the (dimensionless) number of decays for a constant activity (N = t*A).
        /// </summary>
        public static TValue operator *(Time<TValue> left, Radioactivity<TValue> right)
        {
            return left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value;
        }
    }
}
