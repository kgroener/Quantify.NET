using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Pressure), 1, typeof(Time), 1)]
    [UnitDefinition("P", "poise", Alias="Pa.s", Factor=10, AllowPrefixes=true)]
    [UnitDefinition("reyn", "Reyn", Alias = "lbf.in^-2.s")]
    internal class DynamicViscosityMetadata : QuantityMetadataBase<DynamicViscosity, DynamicViscosityUnit, DynamicViscosityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Pressure * c.Time
        };

        public override DynamicViscosityUnit SI => DynamicViscosityUnit.PascalSecond;

        public override DynamicViscosity CreateQuantity(double value, string unit)
        {
            return new DynamicViscosity(value, (DynamicViscosityUnit)unit);
        }
    }
}