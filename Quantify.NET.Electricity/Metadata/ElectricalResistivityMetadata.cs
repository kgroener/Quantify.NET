using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(ElectricalResistance), 1, typeof(Length), 1)]
    internal class ElectricalResistivityMetadata : QuantityMetadataBase<ElectricalResistivity, ElectricalResistivityUnit, ElectricalResistivityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricalResistance * c.Length
        };

        public override ElectricalResistivityUnit SI => ElectricalResistivityUnit.OhmMeter;

        public override ElectricalResistivity CreateQuantity(double value, string unit)
        {
            return new ElectricalResistivity(value, (ElectricalResistivityUnit)unit);
        }
    }
}