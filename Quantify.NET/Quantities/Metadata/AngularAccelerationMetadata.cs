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
    [UnitDefinitionFromComposition(typeof(Angle), 1, typeof(Time), -2)]
    internal class AngularAccelerationMetadata : QuantityMetadataBase<AngularAcceleration, AngularAccelerationUnit, AngularAccelerationMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Angle() / (c.Time() ^ 2)
        };

        public override AngularAccelerationUnit SI => AngularAccelerationUnit.Radian.Per.SecondSquared;
        public override AngularAcceleration CreateQuantity(double value, string unit)
        {
            return new AngularAcceleration(value, AngularAccelerationUnit.Parse(unit));
        }
    }
}
