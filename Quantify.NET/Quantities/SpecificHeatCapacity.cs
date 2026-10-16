using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;
using System.Numerics;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Specific heat capacity is the heat required to raise the temperature of a unit of mass by one unit of temperature.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct SpecificHeatCapacity : IQuantity<SpecificHeatCapacity, double, SpecificHeatCapacityUnit>
    {
    }

    /// <summary>
    /// Specific heat capacity is the heat required to raise the temperature of a unit of mass by one unit of temperature.
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct SpecificHeatCapacity<TValue> : IQuantity<SpecificHeatCapacity<TValue>, TValue, SpecificHeatCapacityUnit>
        where TValue : struct, IFloatingPoint<TValue>, IPowerFunctions<TValue>
    {
    }
}
