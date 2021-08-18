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
    [UnitDefinitionFromComposition(typeof(Pressure), 1, typeof(Time), 1)]
    [UnitDefinition("P", "poise", Alias="Pa.s", Factor=10, AllowPrefixes=true)]
    [UnitDefinition("reyn", "Reyn", Alias = "lbf.in^-2.s")]
    internal class DynamicViscosityMetadata : QuantityMetadataBase<DynamicViscosity, DynamicViscosityUnit, DynamicViscosityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Pressure() * c.Time()
        };

        public override DynamicViscosityUnit SI => DynamicViscosityUnit.Pascal.Second;

        public override DynamicViscosity CreateQuantity(double value, string unit)
        {
            return new DynamicViscosity(value, (DynamicViscosityUnit)unit);
        }
    }
}