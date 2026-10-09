using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
}
