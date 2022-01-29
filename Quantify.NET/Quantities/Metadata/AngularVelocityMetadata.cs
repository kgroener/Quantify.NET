using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Angle), 1, typeof(Time), -1)]
    internal class AngularVelocityMetadata : QuantityMetadataBase<AngularVelocity, AngularVelocityUnit, AngularVelocityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Angle() / c.Time()
        };

        public override AngularVelocityUnit SI => AngularVelocityUnit.Radian.Per.Second;
        public override AngularVelocity CreateQuantity(double value, string unit)
        {
            return new AngularVelocity(value, AngularVelocityUnit.Parse(unit));
        }
    }
}
