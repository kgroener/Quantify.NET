using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of mass flow, a measure of the mass of a substance passing per unit of time. The SI unit is the kilogram per second (kg/s).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MassFlow : IQuantity<MassFlow, double, MassFlowUnit>,
        IMultiplyOperators<MassFlow, Velocity, Force>,
        IDivisionOperators<MassFlow, Density, VolumeFlow>,
        IMultiplyOperators<MassFlow, Time, Mass>
    {
        

        /// <summary>
        /// Multiplies a mass flow by a time resulting in mass (m = q*t).
        /// </summary>
        public static Mass operator *(MassFlow left, Time right)
        {
            if (((ICompositeUnit<MassUnit, TimeUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Mass.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a mass flow resulting in mass (m = t*q).
        /// </summary>
        public static Mass operator *(Time left, MassFlow right)
        {
            if (((ICompositeUnit<MassUnit, TimeUnit>)right.Unit).TryGetComponents(out MassUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Mass.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a mass flow by a density resulting in volume flow (Q = q/rho).
        /// </summary>
        public static VolumeFlow operator /(MassFlow left, Density right)
        {
            return VolumeFlow.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeFlowUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a mass flow by a velocity resulting in force/thrust (F = q*v).
        /// </summary>
        public static Force operator *(MassFlow left, Velocity right)
        {
            return Force.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a velocity by a mass flow resulting in force/thrust (F = v*q).
        /// </summary>
        public static Force operator *(Velocity left, MassFlow right)
        {
            return Force.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Represents the quantity of mass flow, a measure of the mass of a substance passing per unit of time. The SI unit is the kilogram per second (kg/s).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct MassFlow<TValue> : IQuantity<MassFlow<TValue>, TValue, MassFlowUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        

        /// <summary>
        /// Multiplies a mass flow by a time resulting in mass (m = q*t).
        /// </summary>
        public static Mass<TValue> operator *(MassFlow<TValue> left, Time<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, TimeUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out TimeUnit? rightUnit))
            {
                return Mass<TValue>.Of(left.Value * right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a time by a mass flow resulting in mass (m = t*q).
        /// </summary>
        public static Mass<TValue> operator *(Time<TValue> left, MassFlow<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, TimeUnit>)right.Unit).TryGetComponents(out MassUnit? resultUnit, out TimeUnit? leftUnit))
            {
                return Mass<TValue>.Of(left.ConvertTo(leftUnit).Value * right.Value, resultUnit.Simplify());
            }

            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a mass flow by a density resulting in volume flow (Q = q/rho).
        /// </summary>
        public static VolumeFlow<TValue> operator /(MassFlow<TValue> left, Density<TValue> right)
        {
            return VolumeFlow<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeFlowUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a mass flow by a velocity resulting in force/thrust (F = q*v).
        /// </summary>
        public static Force<TValue> operator *(MassFlow<TValue> left, Velocity<TValue> right)
        {
            return Force<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a velocity by a mass flow resulting in force/thrust (F = v*q).
        /// </summary>
        public static Force<TValue> operator *(Velocity<TValue> left, MassFlow<TValue> right)
        {
            return Force<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }
    }
}
