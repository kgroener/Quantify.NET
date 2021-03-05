using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.SI
{
    internal class TemperatureMetadata : QuantityMetadataBase<Temperature, TemperatureMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Temperature
        };

        public override SIDimensions Dimensions => new SIDimensions { Temperature = 1 };
        public override string SI => "K";

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return new Dictionary<string, Lazy<UnitDefinition>>
            {
                {
                    "K", new Lazy<UnitDefinition>(() => new UnitDefinition("Kelvin",
                        v => v, si => si,
                        UnitMetadataFlags.SI | UnitMetadataFlags.NoPrefixAllowed, 1))
                },
                {
                    "°C", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Celsius",
                        v => v + 273.15, si => si - 273.15,
                        UnitMetadataFlags.NoPrefixAllowed, 1))
                },
                {
                    "°F", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Fahrenheit",
                        v => ((v - 32) * (5d / 9d)) + 273.15, si => ((si - 273.15) * (9d / 5d)) + 32,
                        UnitMetadataFlags.NoPrefixAllowed, 9d / 5d))
                },
                {
                    "°R", new Lazy<UnitDefinition>(() => new UnitDefinition("degree Rankine",
                        v => v * (5d / 9d), si => si * (9d / 5d),
                        UnitMetadataFlags.NoPrefixAllowed, 9d / 5d))
                }
            };
        }
    }
}