using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    //[UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Acceleration), 1)]
    [UnitDefinition("N", "newton", AllowPrefixes = true)]
    [UnitDefinition("dyn", "dyne", Factor = 1E-5, AllowPrefixes = true)]
    [UnitDefinition("lbf", "pound-force", Factor = 4.4482216)]
    [UnitDefinition("pdl", "poundal", Factor = 1 / 7.2330)]
    [UnitDefinition("kp", "kilopond", Factor = 9.80665)]
    [UnitDefinition("kip", "kip", Factor = 4448.2216)]
    [UnitDefinition("sn", "sthène", Factor = 1000)]
    [UnitDefinition("gf", "gram-force", Factor = 0.00980665, AllowPrefixes = true)]
    [UnitDefinition("kg.m.s^-2", "kilogram meter per second squared", Alias = "N")]
    internal class ForceMetadata : QuantityMetadataBase<Force, ForceUnit, ForceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass*c.Acceleration
        };

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = 1, Time = -2 };

        public override string SI => "N";

        public override Force CreateQuantity(double value, string unit)
        {
            return new Force(value, (ForceUnit)unit);
        }
    }
}