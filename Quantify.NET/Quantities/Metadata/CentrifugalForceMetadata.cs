using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Helpers;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Force), 1, typeof(Angle), 1)]
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Length), 1, typeof(Angle), 1, typeof(Time), -2)]
    internal class CentrifugalForceMetadata : QuantityMetadataBase<CentrifugalForce, CentrifugalForceUnit, CentrifugalForceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.Force() * c.Angle()
        };

        public override CentrifugalForceUnit SI => CentrifugalForceUnit.Newton.Radian;
        public override CentrifugalForce CreateQuantity(double value, string unit)
        {
            return new CentrifugalForce(value, CentrifugalForceUnit.Parse(unit));
        }
    }
}
