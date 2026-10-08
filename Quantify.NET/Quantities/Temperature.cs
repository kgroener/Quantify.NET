using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    ///     Represents the quantity of temperature, the degree of hotness or coldness of a body or environment. The SI unit is Kelvin (K).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct Temperature : IQuantity<Temperature, double, TemperatureUnit, TemperatureDifference, TemperatureDifferenceUnit>
    {
    }

    /// <summary>
    ///     Represents a difference of temperature. The SI unit is Kelvin (K).
    /// </summary>
    [GeneratedQuantity]
    public readonly partial struct TemperatureDifference : IQuantity<TemperatureDifference, double, TemperatureDifferenceUnit>
    {
    }
}
