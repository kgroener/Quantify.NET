using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("lx", "lux")]
    [UnitDefinitionFromComposition(typeof(LuminousFlux), 1, typeof(Area), -1)]
    internal class IlluminanceMetadata : QuantityMetadataBase<Illuminance, IlluminanceUnit, IlluminanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.LuminousFlux() / c.Area()
        };

        public override IlluminanceUnit SI => IlluminanceUnit.Lux;

        public override Illuminance CreateQuantity(double value, string unit)
        {
            return new Illuminance(value, IlluminanceUnit.Parse(unit));
        }
    }
}