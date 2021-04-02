using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("K", "Kelvin")]
    [UnitDefinition("°C", "degree Celsius", PostOffset = 273.15)]
    [UnitDefinition("°F", "degree Fahrenheit", Factor = 5d / 9d, PreOffset = -32, PostOffset = 273.15)]
    [UnitDefinition("°R", "degree Rankine", Factor = 5d / 9d)]
    [UnitDefinition("°De", "degree Delisle", Factor = 2d / 3d, PreOffset = -100, PostOffset = 273.15)]
    [UnitDefinition("°N", "degree Newton", Factor = 100d / 33d, PostOffset = 273.15)]
    [UnitDefinition("°Ré", "degree Réaumur", Factor = 5d / 4d, PostOffset = 273.15)]
    [UnitDefinition("°Rø", "degree Rømer", Factor = 40d / 21d, PreOffset = -7.5)]
    internal class TemperatureMetadata : QuantityMetadataBase<Temperature, TemperatureUnit, TemperatureMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Temperature = 1 };
        public override string SI => "K";

        public override Temperature CreateQuantity(double value, string unit)
        {
            return new Temperature(value, (TemperatureUnit)unit);
        }
    }
}