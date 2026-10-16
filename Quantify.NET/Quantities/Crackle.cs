using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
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
    /// Crackle is the fifth time derivative of position.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Crackle : IQuantity<Crackle, double, CrackleUnit>,
        System.Numerics.IMultiplyOperators<Crackle, Time, Snap>,
        System.Numerics.IDivisionOperators<Crackle, Time, Pop>
    {
        /// <summary>
        /// Multiplies crackle by time resulting in snap.
        /// </summary>
        public static Snap operator *(Crackle left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Snap.Of(value * time, SnapUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Multiplies time by crackle resulting in snap.
        /// </summary>
        public static Snap operator *(Time left, Crackle right) => right * left;

        /// <summary>
        /// Divides crackle by time resulting in pop.
        /// </summary>
        public static Pop operator /(Crackle left, Time right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Pop.Of(value / time, PopUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }

    /// <summary>
    /// Crackle is the fifth time derivative of position.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Crackle<TValue> : IQuantity<Crackle<TValue>, TValue, CrackleUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies crackle by time resulting in snap.
        /// </summary>
        public static Snap<TValue> operator *(Crackle<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Snap<TValue>.Of(value * time, SnapUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }

        /// <summary>
        /// Multiplies time by crackle resulting in snap.
        /// </summary>
        public static Snap<TValue> operator *(Time<TValue> left, Crackle<TValue> right) => right * left;

        /// <summary>
        /// Divides crackle by time resulting in pop.
        /// </summary>
        public static Pop<TValue> operator /(Crackle<TValue> left, Time<TValue> right)
        {
            var (value, time, lengthUnit, timeUnit) = ArithmeticHelper.AlignKinematic(left.Value, left.Unit, right);
            return Pop<TValue>.Of(value / time, PopUnit.CreateFrom(lengthUnit, timeUnit).Simplify());
        }
    }
}
