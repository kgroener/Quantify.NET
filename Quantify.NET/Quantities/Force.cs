using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Force is the push or pull exerted on an object to change its motion.
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Force : IQuantity<Force, double, ForceUnit>,
        IMultiplyOperators<Force, Length, Energy>,
        IMultiplyOperators<Force, Velocity, Power>,
        IMultiplyOperators<Force, Time, Impulse>,
        IDivisionOperators<Force, Acceleration, Mass>,
        IDivisionOperators<Force, Mass, Acceleration>,
        IDivisionOperators<Force, Pressure, Area>,
        IDivisionOperators<Force, Area, Pressure>,
        IDivisionOperators<Force, ElectricFieldStrength, ElectricCharge>,
        IDivisionOperators<Force, ElectricCharge, ElectricFieldStrength>
    {
       

        /// <summary>
        /// Divides a force by an electric charge resulting in electric field strength (E = F/q).
        /// </summary>
        public static ElectricFieldStrength operator /(Force left, ElectricCharge right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricFieldStrength.Of(left.Value / right.Value, ElectricFieldStrengthUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricFieldStrength.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricFieldStrengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by an electric field strength resulting in electric charge (q = F/E).
        /// </summary>
        public static ElectricCharge operator /(Force left, ElectricFieldStrength right)
        {
            return ElectricCharge.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by an area resulting in pressure (p = F/A).
        /// </summary>
        public static Pressure operator /(Force left, Area right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Pressure.Of(left.Value / right.Value, PressureUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Pressure.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by a pressure resulting in area (A = F/p).
        /// </summary>
        public static Area operator /(Force left, Pressure right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by a mass resulting in acceleration (a = F/m).
        /// </summary>
        public static Acceleration operator /(Force left, Mass right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? rightUnit, out AccelerationUnit? resultUnit))
            {
                return Acceleration.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Acceleration.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by an acceleration resulting in mass (m = F/a).
        /// </summary>
        public static Mass operator /(Force left, Acceleration right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out AccelerationUnit? rightUnit))
            {
                return Mass.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a force by a time resulting in impulse (J = F*t).
        /// </summary>
        public static Impulse operator *(Force left, Time right)
        {
            return Impulse.Of(left.Value * right.Value, ImpulseUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by a force resulting in impulse (J = t*F).
        /// </summary>
        public static Impulse operator *(Time left, Force right)
        {
            return Impulse.Of(left.Value * right.Value, ImpulseUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a force by a velocity resulting in power (P = F*v).
        /// </summary>
        public static Power operator *(Force left, Velocity right)
        {
            return Power.Of(left.Value * right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a velocity by a force resulting in power (P = v*F).
        /// </summary>
        public static Power operator *(Velocity left, Force right)
        {
            return Power.Of(left.Value * right.Value, PowerUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a force by a length (displacement) resulting in energy/work (W = F*s).
        /// </summary>
        public static Energy operator *(Force left, Length right)
        {
            return Energy.Of(left.Value * right.Value, EnergyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a length (displacement) by a force resulting in energy/work (W = s*F).
        /// </summary>
        public static Energy operator *(Length left, Force right)
        {
            return Energy.Of(left.Value * right.Value, EnergyUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }
    }

    /// <summary>
    /// Force is the push or pull exerted on an object to change its motion.
    /// </summary>
    [GeneratedQuantity(ParsePriority = 1)]
    public readonly partial struct Force<TValue> : IQuantity<Force<TValue>, TValue, ForceUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
       

        /// <summary>
        /// Divides a force by an electric charge resulting in electric field strength (E = F/q).
        /// </summary>
        public static ElectricFieldStrength<TValue> operator /(Force<TValue> left, ElectricCharge<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return ElectricFieldStrength<TValue>.Of(left.Value / right.Value, ElectricFieldStrengthUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return ElectricFieldStrength<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricFieldStrengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by an electric field strength resulting in electric charge (q = F/E).
        /// </summary>
        public static ElectricCharge<TValue> operator /(Force<TValue> left, ElectricFieldStrength<TValue> right)
        {
            return ElectricCharge<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, ElectricChargeUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by an area resulting in pressure (p = F/A).
        /// </summary>
        public static Pressure<TValue> operator /(Force<TValue> left, Area<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return Pressure<TValue>.Of(left.Value / right.Value, PressureUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Pressure<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, PressureUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by a pressure resulting in area (A = F/p).
        /// </summary>
        public static Area<TValue> operator /(Force<TValue> left, Pressure<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by a mass resulting in acceleration (a = F/m).
        /// </summary>
        public static Acceleration<TValue> operator /(Force<TValue> left, Mass<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? rightUnit, out AccelerationUnit? resultUnit))
            {
                return Acceleration<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Acceleration<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AccelerationUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a force by an acceleration resulting in mass (m = F/a).
        /// </summary>
        public static Mass<TValue> operator /(Force<TValue> left, Acceleration<TValue> right)
        {
            if (((ICompositeUnit<MassUnit, AccelerationUnit>)left.Unit).TryGetComponents(out MassUnit? resultUnit, out AccelerationUnit? rightUnit))
            {
                return Mass<TValue>.Of(left.Value / right.ConvertTo(rightUnit).Value, resultUnit.Simplify());
            }

            return Mass<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a force by a time resulting in impulse (J = F*t).
        /// </summary>
        public static Impulse<TValue> operator *(Force<TValue> left, Time<TValue> right)
        {
            return Impulse<TValue>.Of(left.Value * right.Value, ImpulseUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a time by a force resulting in impulse (J = t*F).
        /// </summary>
        public static Impulse<TValue> operator *(Time<TValue> left, Force<TValue> right)
        {
            return Impulse<TValue>.Of(left.Value * right.Value, ImpulseUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a force by a velocity resulting in power (P = F*v).
        /// </summary>
        public static Power<TValue> operator *(Force<TValue> left, Velocity<TValue> right)
        {
            return Power<TValue>.Of(left.Value * right.Value, PowerUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a velocity by a force resulting in power (P = v*F).
        /// </summary>
        public static Power<TValue> operator *(Velocity<TValue> left, Force<TValue> right)
        {
            return Power<TValue>.Of(left.Value * right.Value, PowerUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a force by a length (displacement) resulting in energy/work (W = F*s).
        /// </summary>
        public static Energy<TValue> operator *(Force<TValue> left, Length<TValue> right)
        {
            return Energy<TValue>.Of(left.Value * right.Value, EnergyUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a length (displacement) by a force resulting in energy/work (W = s*F).
        /// </summary>
        public static Energy<TValue> operator *(Length<TValue> left, Force<TValue> right)
        {
            return Energy<TValue>.Of(left.Value * right.Value, EnergyUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }
    }
}
