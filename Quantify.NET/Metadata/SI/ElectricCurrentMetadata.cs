using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("A", "ampere", AllowPrefixes = true)]
    internal class ElectricCurrentMetadata : QuantityMetadataBase<ElectricCurrent, ElectricCurrentUnit, ElectricCurrentMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override ElectricCurrentUnit SI => ElectricCurrentUnit.Ampere;

        public override ElectricCurrent CreateQuantity(double value, string unit)
        {
            return new ElectricCurrent(value, (ElectricCurrentUnit)unit);
        }
    }
}