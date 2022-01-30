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
    [UnitDefinitionFromComposition(typeof(ElectricCurrent), 1, typeof(Length), -1)]
    internal class MagneticFieldStrengthMetadata : QuantityMetadataBase<MagneticFieldStrength, MagneticFieldStrengthUnit, MagneticFieldStrengthMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.ElectricCurrent() / c.Length()
        };

        public override MagneticFieldStrengthUnit SI => MagneticFieldStrengthUnit.Ampere.Per.Meter;

        public override MagneticFieldStrength CreateQuantity(double value, string unit)
        {
            return new MagneticFieldStrength(value, MagneticFieldStrengthUnit.Parse(unit));
        }
    }
}