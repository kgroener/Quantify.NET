using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of temperature, the degree of hotness or coldness of a body or environment. The SI unit is Kelvin (K).
    /// </summary>
    public class Temperature : Quantity<Temperature, TemperatureUnit>, IQuantityMetadata<Temperature, TemperatureUnit>
    {
        public Temperature(double value, TemperatureUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new(temperature: 1);

        public static Temperature Create(double value, TemperatureUnit unit)
        {
            return new Temperature(value, unit);
        }
    }
}
