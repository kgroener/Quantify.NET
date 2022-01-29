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
    [UnitDefinitionFromComposition(typeof(ElectricCharge), 1, typeof(Area), -1)]
    internal class ElectricDisplacementFieldMetadata : QuantityMetadataBase<ElectricDisplacementField, ElectricDisplacementFieldUnit, ElectricDisplacementFieldMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.ElectricCharge() / c.Area()
        };

        public override ElectricDisplacementFieldUnit SI => ElectricDisplacementFieldUnit.Coulomb.Per.MeterSquared;

        public override ElectricDisplacementField CreateQuantity(double value, string unit)
        {
            return new ElectricDisplacementField(value, ElectricDisplacementFieldUnit.Parse(unit));
        }
    }
}