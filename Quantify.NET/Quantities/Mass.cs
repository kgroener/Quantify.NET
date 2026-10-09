using Quantify.NET.Quantities.Base;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of mass, a measure of resistance to acceleration. The SI unit is the kilogram (kg).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Mass :
        IQuantity<Mass, double, MassUnit>,
        IMultiplyOperators<Mass, SpecificHeatCapacity, HeatCapacity>,
        IDivisionOperators<Mass, MassFlow, Time>,
        IDivisionOperators<Mass, Time, MassFlow>,
        IMultiplyOperators<Mass, Velocity, Momentum>,
        IDivisionOperators<Mass, LinearDensity, Length>,
        IDivisionOperators<Mass, Length, LinearDensity>,
        IDivisionOperators<Mass, Area, AreaDensity>
    {
        /// <summary>
        /// Divides the mass by an area to get an area density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static AreaDensity operator /(Mass left, Area right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return AreaDensity.Of(left.Value / right.Value, AreaDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return AreaDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, AreaDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides the mass by a volume to get a density.
        /// </summary>
        /// <param name="left"></param>
        /// <param name="right"></param>
        /// <returns></returns>
        public static Density operator /(Mass left, Volume right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return Density.Of(left.Value / right.Value, DensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return Density.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, DensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a mass by a length resulting in linear density (kg/m).
        /// </summary>
        public static LinearDensity operator /(Mass left, Length right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return LinearDensity.Of(left.Value / right.Value, LinearDensityUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return LinearDensity.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LinearDensityUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a mass by a linear density resulting in length (m = m/lambda).
        /// </summary>
        public static Length operator /(Mass left, LinearDensity right)
        {
            return Length.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, LengthUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a mass by a velocity resulting in momentum (p = m*v).
        /// </summary>
        public static Momentum operator *(Mass left, Velocity right)
        {
            return Momentum.Of(left.Value * right.Value, MomentumUnit.CreateFrom(left.Unit, right.Unit).Simplify());
        }

        /// <summary>
        /// Multiplies a velocity by a mass resulting in momentum (p = v*m).
        /// </summary>
        public static Momentum operator *(Velocity left, Mass right)
        {
            return Momentum.Of(left.Value * right.Value, MomentumUnit.CreateFrom(right.Unit, left.Unit).Simplify());
        }

        /// <summary>
        /// Divides a mass by a time resulting in mass flow (kg/s).
        /// </summary>
        public static MassFlow operator /(Mass left, Time right)
        {
            if (right.Unit.Abbreviation.IndexOf('.') < 0)
            {
                return MassFlow.Of(left.Value / right.Value, MassFlowUnit.CreateFrom(left.Unit, right.Unit).Simplify());
            }

            return MassFlow.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, MassFlowUnit.BaseUnit);
        }

        /// <summary>
        /// Divides a mass by a mass flow resulting in time (t = m/q).
        /// </summary>
        public static Time operator /(Mass left, MassFlow right)
        {
            return Time.Of(left.ConvertToBaseUnit().Value / right.ConvertToBaseUnit().Value, TimeUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a mass by a specific heat capacity resulting in heat capacity (C = m*c).
        /// </summary>
        public static HeatCapacity operator *(Mass left, SpecificHeatCapacity right)
        {
            return HeatCapacity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatCapacityUnit.BaseUnit);
        }

        /// <summary>
        /// Multiplies a specific heat capacity by a mass resulting in heat capacity (C = c*m).
        /// </summary>
        public static HeatCapacity operator *(SpecificHeatCapacity left, Mass right)
        {
            return HeatCapacity.Of(left.ConvertToBaseUnit().Value * right.ConvertToBaseUnit().Value, HeatCapacityUnit.BaseUnit);
        }
    }
}
