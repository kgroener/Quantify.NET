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
    [UnitDefinitionFromComposition(typeof(Area), 1, typeof(Time), -1)]
    [UnitDefinition("St", "Stokes", Alias = "cm^2.s^-1", AllowPrefixes = true)]
    internal class KinematicViscosityMetadata : QuantityMetadataBase<KinematicViscosity, KinematicViscosityUnit, KinematicViscosityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Area() / c.Time()
        };

        public override KinematicViscosityUnit SI => KinematicViscosityUnit.MeterSquared.Per.Second;

        public override KinematicViscosity CreateQuantity(double value, string unit)
        {
            return new KinematicViscosity(value, (KinematicViscosityUnit)unit);
        }
    }
}