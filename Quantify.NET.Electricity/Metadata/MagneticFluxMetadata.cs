using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Electricity.Units;
using Quantify.NET.Extensions;
using Quantify.NET.Electricity.Extensions;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Metadata.Base;

namespace Quantify.NET.Electricity.Metadata
{
    [UnitDefinition("Wb", "weber", AllowPrefixes = true)]
    [UnitDefinition("Mx", "maxwell", Factor = 1E8, AllowPrefixes = true)]
    [UnitDefinitionFromComposition(typeof(ElectricPotential), 1, typeof(Time), 1)]
    internal class MagneticFluxMetadata : QuantityMetadataBase<MagneticFlux, MagneticFluxUnit, MagneticFluxMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricPotential() * c.Time()
        };

        public override MagneticFluxUnit SI => MagneticFluxUnit.Weber;

        public override MagneticFlux CreateQuantity(double value, string unit)
        {
            return new MagneticFlux(value, (MagneticFluxUnit)unit);
        }
    }
}