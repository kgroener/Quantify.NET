using Quantify.NET.Attributes;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System;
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

    /// <summary>
    /// Pressure is the force applied perpendicular to the surface of an object per unit area over which that force is distributed.
    /// </summary>
    /// <typeparam name="TValue">The numeric type of the pressure value.</typeparam>
    /// <typeparam name="TReference">The reference pressure type.</typeparam>
    [GeneratedQuantity]
    public readonly partial struct Pressure<TValue, TReference> : IQuantity<Pressure<TValue, TReference>, TValue, PressureUnit<TReference>, Pressure<TValue, Differential>, PressureUnit<Differential>>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
        where TReference : IPressureOffset<TReference>
    {
        /// <summary>
        /// Explicitly casts a <see cref="Pressure{TValue, TReference}"/> to a <see cref="Pressure{TValue}"/> by converting the value to the base form of the unit.
        /// It does not change the value, it is just reinterpreted. Use <see cref="ConvertTo{TReferenceTo}"/> to convert to a specific reference pressure.
        /// </summary>
        /// <param name="pressure"></param>
        public static explicit operator Pressure<TValue>(Pressure<TValue, TReference> pressure)
        {
            return Pressure<TValue>.Of(pressure.Value, pressure.Unit.BaseForm);
        }

        /// <summary>
        /// Converts the pressure to the specified reference pressure.
        /// </summary>
        /// <typeparam name="TReferenceTo">The reference pressure type to convert to.</typeparam>
        /// <returns>The pressure expressed using the specified reference pressure.</returns>
        public Pressure<TValue, TReferenceTo> ConvertTo<TReferenceTo>()
            where TReferenceTo : IPressureOffset<TReferenceTo>
        {
            return TReference.ConvertTo<TValue, TReferenceTo>(this);
        }
    }

    /// <summary>
    /// An absolute pressure offset
    /// </summary>
    public struct Absolute : IPressureOffset<Absolute>
    {
        /// <inheritdoc/>
        public static string PostFix { get; } = "(a)";

        /// <inheritdoc/>
        public static Pressure<Rational128> Reference { get; } = Pressure<Rational128>.Of(0, PressureUnit.Pascal);
    }

    /// <summary>
    /// A gauge pressure offset
    /// </summary>
    public struct Gauge : IPressureOffset<Gauge>
    {
        /// <inheritdoc/>
        public static string PostFix { get; } = "(g)";

        /// <inheritdoc/>
        public static Pressure<Rational128> Reference { get; } = Pressure<Rational128>.Of(1, PressureUnit.Atmosphere);
    }

    /// <summary>
    /// A differential pressure offset
    /// </summary>
    public struct Differential : IPressureOffset<Differential>
    {

        /// <inheritdoc/>
        public static string PostFix { get; } = "(d)";

        /// <inheritdoc/>
        public static Pressure<Rational128> Reference { get; } = Pressure<Rational128>.Of(0, PressureUnit.Pascal);

        /// <inheritdoc/>
        public static Pressure<TValue, TReferenceTo> ConvertTo<TValue, TReferenceTo>(Pressure<TValue, Differential> pressure)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TReferenceTo : IPressureOffset<TReferenceTo>
        {
            if (typeof(Differential) == typeof(TReferenceTo))

            {
                return Pressure<TValue, TReferenceTo>.Of(pressure.Value, pressure.Unit.BaseForm.ReferencedTo<TReferenceTo>());
            }

            throw new InvalidOperationException($"Cannot convert from {nameof(Differential)} pressure to {typeof(TReferenceTo).Name} pressure. Reference pressure is unknown.");
        }
    }

    /// <summary>
    /// A pressure offset
    /// </summary>
    public interface IPressureOffset<TSelf>
        where TSelf : IPressureOffset<TSelf>
    {
        /// <summary>
        /// The postfix for the pressure unit
        /// </summary>
        static abstract string PostFix { get; }

        /// <summary>
        /// The reference value for the pressure unit
        /// </summary>
        static abstract Pressure<Rational128> Reference { get; }

        /// <summary>
        /// Converts a pressure with this offset to a pressure with the specified offset.
        /// </summary>
        /// <typeparam name="TValue"></typeparam>
        /// <typeparam name="TReferenceTo"></typeparam>
        /// <param name="pressure"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        static virtual Pressure<TValue, TReferenceTo> ConvertTo<TValue, TReferenceTo>(Pressure<TValue, TSelf> pressure)
            where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
            where TReferenceTo : IPressureOffset<TReferenceTo>
        {
            if (typeof(TSelf) == typeof(TReferenceTo))
            {
                return Pressure<TValue, TReferenceTo>.Of(pressure.Value, pressure.Unit.BaseForm.ReferencedTo<TReferenceTo>());
            }

            if (typeof(TReferenceTo) != typeof(Differential))
            {
                // Cast to the referenceless (absolute) pressure, then subtract the reference pressure of the target offset.
                Pressure<TValue> referencedPressure = (Pressure<TValue>)pressure + TSelf.Reference.Cast<TValue>() - TReferenceTo.Reference.Cast<TValue>();
                return Pressure<TValue, TReferenceTo>.Of(referencedPressure.Value, pressure.Unit.BaseForm.ReferencedTo<TReferenceTo>());
            }

            throw new InvalidOperationException($"Cannot convert from {typeof(TSelf).Name} to {nameof(Differential)} pressure. Reference pressure is unknown.");
        }
    }
}