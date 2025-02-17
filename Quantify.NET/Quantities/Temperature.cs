using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public static Dimensions Dimensions { get; } = new Dimensions { Temperature = 1 };
        
        public static TemperatureUnit[] Units => TemperatureUnit.Units;
        
        public static Temperature Create(double value, TemperatureUnit unit)
        {
            return new Temperature(value, unit);
        }
    }
}
