using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Area is the quantity that expresses the extent of a two-dimensional surface or shape in the plane.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Area : IQuantity<Area, double, AreaUnit>,
        System.Numerics.IMultiplyOperators<Area, Length, Volume>,
        System.Numerics.IDivisionOperators<Area, Length, Length>,
        System.Numerics.IMultiplyOperators<Area, Pressure, Force>
    {
        /// <summary>
        /// Multiplies an area by a length to get a volume (V = A·l).
        /// </summary>
        public static Volume operator *(Area left, Length right)
        {
            if (left.Unit.TryGetLengthComponent(out LengthUnit? length))
            {
                return Volume.Of(left.Value * right.ConvertTo(length).Value, VolumeUnit.CreateFrom(length).Simplify());
            }

            return Volume.Of(left.ConvertTo(AreaUnit.SIBaseUnit).Value * right.ConvertTo(LengthUnit.SIBaseUnit).Value, VolumeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a length by an area to get a volume (V = A·l).
        /// </summary>
        public static Volume operator *(Length left, Area right) => right * left;

        /// <summary>
        /// Divides an area by a length to get a length (l = A / w).
        /// </summary>
        public static Length operator /(Area left, Length right)
        {
            if (left.Unit.TryGetLengthComponent(out LengthUnit? length))
            {
                return Length.Of(left.Value / right.ConvertTo(length).Value, length);
            }

            return Length.Of(left.ConvertTo(AreaUnit.SIBaseUnit).Value / right.ConvertTo(LengthUnit.SIBaseUnit).Value, LengthUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a pressure to get a force (F = p·A).
        /// </summary>
        public static Force operator *(Area left, Pressure right)
        {
            if (right.Unit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                return Force.Of(left.ConvertTo(area).Value * right.Value, force);
            }

            return Force.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a pressure by an area to get a force (F = p·A).
        /// </summary>
        public static Force operator *(Pressure left, Area right) => right * left;

        /// <summary>
        /// Multiplies a loop area by an electric current resulting in magnetic moment (m = A*I).
        /// </summary>
        public static MagneticMoment operator *(Area left, ElectricCurrent right)
        {
            return MagneticMoment.Of(left.Value * right.Value, MagneticMomentUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }
    }

    /// <summary>
    /// Area is the quantity that expresses the extent of a two-dimensional surface or shape in the plane.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Area<TValue> : IQuantity<Area<TValue>, TValue, AreaUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
        /// <summary>
        /// Multiplies an area by a length to get a volume (V = A·l).
        /// </summary>
        public static Volume<TValue> operator *(Area<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetLengthComponent(out LengthUnit? length))
            {
                return Volume<TValue>.Of(left.Value * right.ConvertTo(length).Value, VolumeUnit.CreateFrom(length).Simplify());
            }

            return Volume<TValue>.Of(left.ConvertTo(AreaUnit.SIBaseUnit).Value * right.ConvertTo(LengthUnit.SIBaseUnit).Value, VolumeUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies a length by an area to get a volume (V = A·l).
        /// </summary>
        public static Volume<TValue> operator *(Length<TValue> left, Area<TValue> right) => right * left;

        /// <summary>
        /// Divides an area by a length to get a length (l = A / w).
        /// </summary>
        public static Length<TValue> operator /(Area<TValue> left, Length<TValue> right)
        {
            if (left.Unit.TryGetLengthComponent(out LengthUnit? length))
            {
                return Length<TValue>.Of(left.Value / right.ConvertTo(length).Value, length);
            }

            return Length<TValue>.Of(left.ConvertTo(AreaUnit.SIBaseUnit).Value / right.ConvertTo(LengthUnit.SIBaseUnit).Value, LengthUnit.SIBaseUnit);
        }

        /// <summary>
        /// Multiplies an area by a pressure to get a force (F = p·A).
        /// </summary>
        public static Force<TValue> operator *(Area<TValue> left, Pressure<TValue> right)
        {
            if (right.Unit.TryGetComponents(out ForceUnit? force, out AreaUnit? area))
            {
                return Force<TValue>.Of(left.ConvertTo(area).Value * right.Value, force);
            }

            return Force<TValue>.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, ForceUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a pressure by an area to get a force (F = p·A).
        /// </summary>
        public static Force<TValue> operator *(Pressure<TValue> left, Area<TValue> right) => right * left;

        /// <summary>
        /// Multiplies a loop area by an electric current resulting in magnetic moment (m = A*I).
        /// </summary>
        public static MagneticMoment<TValue> operator *(Area<TValue> left, ElectricCurrent<TValue> right)
        {
            return MagneticMoment<TValue>.Of(left.Value * right.Value, MagneticMomentUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }
    }
}
