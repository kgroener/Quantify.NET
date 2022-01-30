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
    [UnitDefinition("dpt", "dioptre")]
    [UnitDefinitionFromComposition(typeof(Length), -1)]
    internal class OpticalPowerMetadata : QuantityMetadataBase<OpticalPower, OpticalPowerUnit, OpticalPowerMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Length()^-1
        };

        public override OpticalPowerUnit SI => OpticalPowerUnit.Dioptre;

        public override OpticalPower CreateQuantity(double value, string unit)
        {
            return new OpticalPower(value, OpticalPowerUnit.Parse(unit));
        }
    }
}