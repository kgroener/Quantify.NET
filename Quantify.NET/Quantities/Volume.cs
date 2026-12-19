using Quantify.NET.Quantities.Base;
using System.Numerics;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Volume : IQuantity<Volume, double, VolumeUnit>,
        IDivisionOperators<Volume, VolumeFlow, Time>,
        IDivisionOperators<Volume, Time, VolumeFlow>,
        IDivisionOperators<Volume, Area, Length>,
        IDivisionOperators<Volume, Length, Area>
    {
        

        /// <summary>
        /// Divides a volume by a length resulting in area (A = V/L).
        /// </summary>
        public static Area operator /(Volume left, Length right)
        {
            return Area.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by an area resulting in length (L = V/A).
        /// </summary>
        public static Length operator /(Volume left, Area right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a time resulting in volume flow (Q = V/t).
        /// </summary>
        public static VolumeFlow operator /(Volume left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return VolumeFlow.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return VolumeFlow.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time operator /(Volume left, VolumeFlow right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, TimeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Volume<TValue> : IQuantity<Volume<TValue>, TValue, VolumeUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        

        /// <summary>
        /// Divides a volume by a length resulting in area (A = V/L).
        /// </summary>
        public static Area<TValue> operator /(Volume<TValue> left, Length<TValue> right)
        {
            return Area<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by an area resulting in length (L = V/A).
        /// </summary>
        public static Length<TValue> operator /(Volume<TValue> left, Area<TValue> right)
        {
            return Length<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a time resulting in volume flow (Q = V/t).
        /// </summary>
        public static VolumeFlow<TValue> operator /(Volume<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return VolumeFlow<TValue>.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return VolumeFlow<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, VolumeFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a volume by a volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time<TValue> operator /(Volume<TValue> left, VolumeFlow<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToBaseUnit().Value / right.ConvertTo(VolumeFlowUnit.SIBaseUnit).Value, TimeUnit.BaseUnit);
        }
    }

    /// <summary>
    /// Normal volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface specified at normal conditions (0 °C and 1 atm).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct NormalVolume : IQuantity<NormalVolume, double, VolumeUnit<NormalConditions>>,
        IDivisionOperators<NormalVolume, NormalVolumeFlow, Time>,
        IDivisionOperators<NormalVolume, Time, NormalVolumeFlow>
    {
        /// <summary>
        /// Divides a normal volume by a time resulting in normal volume flow (Q = V/t).
        /// </summary>
        public static NormalVolumeFlow operator /(NormalVolume left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return NormalVolumeFlow.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit.BaseForm, right.Unit).Simplify().Normal());
            }

            return NormalVolumeFlow.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, VolumeFlowUnit<NormalConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Divides a normal volume by a normal volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time operator /(NormalVolume left, NormalVolumeFlow right)
        {
            return Time.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Converts a normal volume to the standard volume of the same amount of (ideal) gas (Vₛ = Vₙ · (pₙ / pₛ) · (Tₛ / Tₙ)).
        /// </summary>
        public static explicit operator StandardVolume(NormalVolume volume)
        {
            return StandardVolume.Of(volume.Value * UnitConditions.GetVolumeRatio<NormalConditions, StandardConditions>(), volume.Unit.BaseForm.Standard());
        }
    }

    /// <summary>
    /// Normal volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface specified at normal conditions (0 °C and 1 atm).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct NormalVolume<TValue> : IQuantity<NormalVolume<TValue>, TValue, VolumeUnit<NormalConditions>>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides a normal volume by a time resulting in normal volume flow (Q = V/t).
        /// </summary>
        public static NormalVolumeFlow<TValue> operator /(NormalVolume<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return NormalVolumeFlow<TValue>.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit.BaseForm, right.Unit).Simplify().Normal());
            }

            return NormalVolumeFlow<TValue>.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, VolumeFlowUnit<NormalConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Divides a normal volume by a normal volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time<TValue> operator /(NormalVolume<TValue> left, NormalVolumeFlow<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Converts a normal volume to the standard volume of the same amount of (ideal) gas (Vₛ = Vₙ · (pₙ / pₛ) · (Tₛ / Tₙ)).
        /// </summary>
        public static explicit operator StandardVolume<TValue>(NormalVolume<TValue> volume)
        {
            return StandardVolume<TValue>.Of(volume.Value * TValue.CreateChecked(UnitConditions.GetVolumeRatio<NormalConditions, StandardConditions>()), volume.Unit.BaseForm.Standard());
        }
    }

    /// <summary>
    /// Standard volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface specified at standard conditions (20 °C and 1 atm).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct StandardVolume : IQuantity<StandardVolume, double, VolumeUnit<StandardConditions>>,
        IDivisionOperators<StandardVolume, StandardVolumeFlow, Time>,
        IDivisionOperators<StandardVolume, Time, StandardVolumeFlow>
    {
        /// <summary>
        /// Divides a standard volume by a time resulting in standard volume flow (Q = V/t).
        /// </summary>
        public static StandardVolumeFlow operator /(StandardVolume left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return StandardVolumeFlow.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit.BaseForm, right.Unit).Simplify().Standard());
            }

            return StandardVolumeFlow.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, VolumeFlowUnit<StandardConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Divides a standard volume by a standard volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time operator /(StandardVolume left, StandardVolumeFlow right)
        {
            return Time.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Converts a standard volume to the normal volume of the same amount of (ideal) gas (Vₙ = Vₛ · (pₛ / pₙ) · (Tₙ / Tₛ)).
        /// </summary>
        public static explicit operator NormalVolume(StandardVolume volume)
        {
            return NormalVolume.Of(volume.Value * UnitConditions.GetVolumeRatio<StandardConditions, NormalConditions>(), volume.Unit.BaseForm.Normal());
        }
    }

    /// <summary>
    /// Standard volume is the quantity that expresses the three-dimensional space occupied by a substance or enclosed by a surface specified at standard conditions (20 °C and 1 atm).
    /// </summary>
    /// <typeparam name="TValue"></typeparam>
    [GeneratedQuantity]
    public readonly partial struct StandardVolume<TValue> : IQuantity<StandardVolume<TValue>, TValue, VolumeUnit<StandardConditions>>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Divides a standard volume by a time resulting in standard volume flow (Q = V/t).
        /// </summary>
        public static StandardVolumeFlow<TValue> operator /(StandardVolume<TValue> left, Time<TValue> right)
        {
            if (right.Unit.Abbreviation.IndexOf('·') < 0)
            {
                return StandardVolumeFlow<TValue>.Of(left.Value / right.Value, VolumeFlowUnit.CreateFrom(left.Unit.BaseForm, right.Unit).Simplify().Standard());
            }

            return StandardVolumeFlow<TValue>.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, VolumeFlowUnit<StandardConditions>.SIBaseUnit);
        }

        /// <summary>
        /// Divides a standard volume by a standard volume flow resulting in time (t = V/Q).
        /// </summary>
        public static Time<TValue> operator /(StandardVolume<TValue> left, StandardVolumeFlow<TValue> right)
        {
            return Time<TValue>.Of(left.ConvertToSIUnit().Value / right.ConvertToSIUnit().Value, TimeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Converts a standard volume to the normal volume of the same amount of (ideal) gas (Vₙ = Vₛ · (pₛ / pₙ) · (Tₙ / Tₛ)).
        /// </summary>
        public static explicit operator NormalVolume<TValue>(StandardVolume<TValue> volume)
        {
            return NormalVolume<TValue>.Of(volume.Value * TValue.CreateChecked(UnitConditions.GetVolumeRatio<StandardConditions, NormalConditions>()), volume.Unit.BaseForm.Normal());
        }
    }
}
