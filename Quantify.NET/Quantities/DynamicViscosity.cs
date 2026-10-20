using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Dynamic viscosity is a measure of a fluid's resistance to deformation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct DynamicViscosity : IQuantity<DynamicViscosity, double, DynamicViscosityUnit>,
        IDivisionOperators<DynamicViscosity, Pressure, Time>,
        IDivisionOperators<DynamicViscosity, Time, Pressure>,
        IDivisionOperators<DynamicViscosity, Density, KinematicViscosity>
    {
        /// <summary>
        /// Divides the dynamic viscosity by pressure resulting in time
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time operator /(DynamicViscosity left, Pressure right)
        {
            if (left.Unit.TryGetComponents(out PressureUnit? pressure, out TimeUnit? time))
            {
                right = right.ConvertTo(pressure);
                return Time.Of(left.Value / right.Value, time);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Time.Of(leftBase.Value / rightBase.Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by time resulting in pressure
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Pressure operator /(DynamicViscosity left, Time right)
        {
            if (left.Unit.TryGetComponents(out PressureUnit? pressure, out TimeUnit? time))
            {
                right = right.ConvertTo(time);
                return Pressure.Of(left.Value / right.Value, pressure);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Pressure.Of(leftBase.Value / rightBase.Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by density resulting in kinematic viscosity
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static KinematicViscosity operator /(DynamicViscosity left, Density right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? time))
            {
                right = right.ConvertTo(DensityUnit.CreateFrom(mass, length).Simplify());
                return KinematicViscosity.Of(left.Value / right.Value, KinematicViscosityUnit.CreateFrom(length, time).Simplify());
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return KinematicViscosity.Of(leftBase.Value / rightBase.Value, KinematicViscosityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by kinematic viscosity resulting in density (rho = mu / nu).
        /// </summary>
        public static Density operator /(DynamicViscosity left, KinematicViscosity right)
        {
            var density = Density.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, DensityUnit.BaseUnit);
            if (left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? _))
            {
                return density.ConvertTo(DensityUnit.CreateFrom(mass, length).Simplify());
            }

            return density;
        }
    }

    /// <summary>
    /// Dynamic viscosity is a measure of a fluid's resistance to deformation.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct DynamicViscosity<TValue> : IQuantity<DynamicViscosity<TValue>, TValue, DynamicViscosityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides the dynamic viscosity by pressure resulting in time
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Time<TValue> operator /(DynamicViscosity<TValue> left, Pressure<TValue> right)
        {
            if (left.Unit.TryGetComponents(out PressureUnit? pressure, out TimeUnit? time))
            {
                right = right.ConvertTo(pressure);
                return Time<TValue>.Of(left.Value / right.Value, time);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Time<TValue>.Of(leftBase.Value / rightBase.Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by time resulting in pressure
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Pressure<TValue> operator /(DynamicViscosity<TValue> left, Time<TValue> right)
        {
            if (left.Unit.TryGetComponents(out PressureUnit? pressure, out TimeUnit? time))
            {
                right = right.ConvertTo(time);
                return Pressure<TValue>.Of(left.Value / right.Value, pressure);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Pressure<TValue>.Of(leftBase.Value / rightBase.Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by density resulting in kinematic viscosity
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static KinematicViscosity<TValue> operator /(DynamicViscosity<TValue> left, Density<TValue> right)
        {
            if (left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? time))
            {
                right = right.ConvertTo(DensityUnit.CreateFrom(mass, length).Simplify());
                return KinematicViscosity<TValue>.Of(left.Value / right.Value, KinematicViscosityUnit.CreateFrom(length, time).Simplify());
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return KinematicViscosity<TValue>.Of(leftBase.Value / rightBase.Value, KinematicViscosityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the dynamic viscosity by kinematic viscosity resulting in density (rho = mu / nu).
        /// </summary>
        public static Density<TValue> operator /(DynamicViscosity<TValue> left, KinematicViscosity<TValue> right)
        {
            var density = Density<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, DensityUnit.BaseUnit);
            if (left.Unit.TryGetComponents(out MassUnit? mass, out LengthUnit? length, out TimeUnit? _))
            {
                return density.ConvertTo(DensityUnit.CreateFrom(mass, length).Simplify());
            }

            return density;
        }
    }
}
