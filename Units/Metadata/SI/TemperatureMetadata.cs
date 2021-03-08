using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class TemperatureMetadata : QuantityMetadataBase<Temperature, TemperatureMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Temperature = 1 };
        public override string SI => "K";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {  "K", new Lazy<UnitDefinition>(() => new UnitDefinition("Kelvin", 1, flags: UnitMetadataFlags.SI | UnitMetadataFlags.NoPrefixAllowed)) },
                { "°C", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Celsius", 1, 0, 273.15, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "°F", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Fahrenheit", 5d/9d, -32, 273.15, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "°R", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Rankine", 5d/9d, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "°De", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Delisle", 2d/3d, -100, 273.15, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "°N", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Newton", 100d/33d, 0, 273.15, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "°Ré", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Réaumur", 5d/4d, 0, 273.15, flags: UnitMetadataFlags.NoPrefixAllowed)) },
                { "°Rø", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Rømer", 40d/21d, -7.5, flags: UnitMetadataFlags.NoPrefixAllowed)) },
            };
        }
    }
}