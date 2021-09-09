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
    [UnitDefinitionFromComposition(typeof(ElectricalResistance), 1, typeof(Length), 1)]
    internal class ElectricalResistivityMetadata : QuantityMetadataBase<ElectricalResistivity, ElectricalResistivityUnit, ElectricalResistivityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricalResistance() * c.Length()
        };

        public override ElectricalResistivityUnit SI => ElectricalResistivityUnit.Ohm.Meter;

        public override ElectricalResistivity CreateQuantity(double value, string unit)
        {
            return new ElectricalResistivity(value, (ElectricalResistivityUnit)unit);
        }
    }
}