using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities
{
    [UnitDefinitionFromComposition(typeof(ElectricalCapacitance), 1, typeof(Length), -1)]
    internal class PermittivityMetadata : QuantityMetadataBase<Permittivity, PermittivityUnit, PermittivityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.ElectricalCapacitance() / c.Length()
        };

        public override PermittivityUnit SI => PermittivityUnit.Farad.Per.Meter;

        public override Permittivity CreateQuantity(double value, string unit)
        {
            return new Permittivity(value, PermittivityUnit.Parse(unit));
        }
    }
}