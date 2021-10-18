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
    [UnitDefinition("T", "tesla")]
    [UnitDefinitionFromComposition(typeof(MagneticFlux), 1, typeof(Area), -1)]
    internal class MagneticFluxDensityMetadata : QuantityMetadataBase<MagneticFluxDensity, MagneticFluxDensityUnit, MagneticFluxDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.MagneticFlux() / c.Area()
        };

        public override MagneticFluxDensityUnit SI => MagneticFluxDensityUnit.Tesla;

        public override MagneticFluxDensity CreateQuantity(double value, string unit)
        {
            return new MagneticFluxDensity(value, MagneticFluxDensityUnit.Parse(unit));
        }
    }
}