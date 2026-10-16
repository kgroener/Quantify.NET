using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Compressibility is a measure of the relative volume change of a fluid or solid as a response to a pressure (or mean stress) change.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Compressibility : IQuantity<Compressibility, double, CompressibilityUnit>,
        System.Numerics.IMultiplyOperators<Compressibility, Pressure, double>
    {
        /// <summary>
        /// Multiplies a compressibility by a pressure change to get the dimensionless compression magnitude (|dV|/V = beta * dp).
        /// </summary>
        public static double operator *(Compressibility left, Pressure right)
        {
            return left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value;
        }

        /// <summary>
        /// Multiplies a pressure change by a compressibility to get the dimensionless relative volume change.
        /// </summary>
        public static double operator *(Pressure left, Compressibility right) => right * left;
    }

    /// <summary>
    /// Compressibility is a measure of the relative volume change of a fluid or solid as a response to a pressure (or mean stress) change.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Compressibility<TValue> : IQuantity<Compressibility<TValue>, TValue, CompressibilityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies a compressibility by a pressure change to get the dimensionless compression magnitude (|dV|/V = beta * dp).
        /// </summary>
        public static TValue operator *(Compressibility<TValue> left, Pressure<TValue> right)
        {
            return left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value;
        }

        /// <summary>
        /// Multiplies a pressure change by a compressibility to get the dimensionless relative volume change.
        /// </summary>
        public static TValue operator *(Pressure<TValue> left, Compressibility<TValue> right) => right * left;
    }
}
