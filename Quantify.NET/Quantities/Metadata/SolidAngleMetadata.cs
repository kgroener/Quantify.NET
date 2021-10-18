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
    [UnitDefinition("sr", "steradian", AllowPrefixes = true)]
    internal class SolidAngleMetadata : QuantityMetadataBase<SolidAngle, SolidAngleUnit, SolidAngleMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => (c.Length()^2) / (c.Length()^2)
        };

        public override SolidAngleUnit SI => SolidAngleUnit.Steradian;

        public override SolidAngle CreateQuantity(double value, string unit)
        {
            return new SolidAngle(value, SolidAngleUnit.Parse(unit));
        }
    }
}