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
    [UnitDefinition("lm", "lumen")]
    [UnitDefinitionFromComposition(typeof(LuminousIntensity), 1, typeof(SolidAngle), 1)]
    internal class LuminousFluxMetadata : QuantityMetadataBase<LuminousFlux, LuminousFluxUnit, LuminousFluxMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.LuminousIntensity() * c.SolidAngle()
        };

        public override LuminousFluxUnit SI => LuminousFluxUnit.Lumen;

        public override LuminousFlux CreateQuantity(double value, string unit)
        {
            return new LuminousFlux(value, LuminousFluxUnit.Parse(unit));
        }
    }
}