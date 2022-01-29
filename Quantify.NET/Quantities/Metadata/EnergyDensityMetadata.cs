using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Volume), -1)]
    internal class EnergyDensityMetadata : QuantityMetadataBase<EnergyDensity, EnergyDensityUnit, EnergyDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Energy() / c.Volume()
        };

        public override EnergyDensityUnit SI => EnergyDensityUnit.Joule.Per.MeterCubed;

        public override EnergyDensity CreateQuantity(double value, string unit)
        {
            return new EnergyDensity(value, EnergyDensityUnit.Parse(unit));
        }
    }
}