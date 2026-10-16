using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Pressure : IQuantity<Pressure, double, PressureUnit>,
        IDivisionOperators<Pressure, Length, PressureGradient>,
        IMultiplyOperators<Pressure, Volume, Energy>,
        IDivisionOperators<Pressure, Area, Force>,
        IMultiplyOperators<Pressure, Time, DynamicViscosity>
    {
        /// <summary>
        /// Divides the pressure by area resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force operator /(Pressure left, Area right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                right = right.ConvertTo(area);
                return Force.Of(left.Value / right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force.Of(leftBase.Value / rightBase.Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a pressure (shear stress) by a time resulting in dynamic viscosity (Pa*s).
        /// </summary>
        public static DynamicViscosity operator *(Pressure left, Time right)
        {
            return DynamicViscosity.Of(left.Value * right.Value, DynamicViscosityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by a pressure (shear stress) resulting in dynamic viscosity (Pa*s).
        /// </summary>
        public static DynamicViscosity operator *(Time left, Pressure right) => right * left;

        /// <summary>
        /// Multiplies a pressure by a volume resulting in energy (W = p*V).
        /// </summary>
        public static Energy operator *(Pressure left, Volume right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a pressure resulting in energy (W = V*p).
        /// </summary>
        public static Energy operator *(Volume left, Pressure right)
        {
            return Energy.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a pressure by a length resulting in pressure gradient (Pa/m).
        /// </summary>
        public static PressureGradient operator /(Pressure left, Length right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return PressureGradient.Of(left.Value / right.Value, PressureGradientUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return PressureGradient.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PressureGradientUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Pressure<TValue> : IQuantity<Pressure<TValue>, TValue, PressureUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides the pressure by area resulting in force
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Force<TValue> operator /(Pressure<TValue> left, Area<TValue> right)
        {
            if (left.Unit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                right = right.ConvertTo(area);
                return Force<TValue>.Of(left.Value / right.Value, force);
            }

            var leftBase = left.ConvertToBaseUnit();
            var rightBase = right.ConvertToBaseUnit();

            return Force<TValue>.Of(leftBase.Value / rightBase.Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a pressure (shear stress) by a time resulting in dynamic viscosity (Pa*s).
        /// </summary>
        public static DynamicViscosity<TValue> operator *(Pressure<TValue> left, Time<TValue> right)
        {
            return DynamicViscosity<TValue>.Of(left.Value * right.Value, DynamicViscosityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by a pressure (shear stress) resulting in dynamic viscosity (Pa*s).
        /// </summary>
        public static DynamicViscosity<TValue> operator *(Time<TValue> left, Pressure<TValue> right) => right * left;

        /// <summary>
        /// Multiplies a pressure by a volume resulting in energy (W = p*V).
        /// </summary>
        public static Energy<TValue> operator *(Pressure<TValue> left, Volume<TValue> right)
        {
            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a volume by a pressure resulting in energy (W = V*p).
        /// </summary>
        public static Energy<TValue> operator *(Volume<TValue> left, Pressure<TValue> right)
        {
            return Energy<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, EnergyUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a pressure by a length resulting in pressure gradient (Pa/m).
        /// </summary>
        public static PressureGradient<TValue> operator /(Pressure<TValue> left, Length<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return PressureGradient<TValue>.Of(left.Value / right.Value, PressureGradientUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return PressureGradient<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PressureGradientUnit.BaseUnit);
        }
    }

    // TODO
    //[GeneratedQuantity]
    //public readonly partial struct Pressure<TOffset> : IQuantity<Pressure, double, PressureUnit<TOffset>>
    //    where TOffset : IPressureOffset
    //{ 
    
    //}

}
