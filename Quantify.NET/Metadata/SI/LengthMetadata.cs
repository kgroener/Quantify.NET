using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata.SI
{
    [UnitDefinition("m", "meter", AllowPrefixes = true)]
    [UnitDefinition("Å", "ångström", Factor = 1E-10)]
    [UnitDefinition("mi", "mile", Factor = 1 / 0.00062137119)]
    [UnitDefinition("fur", "furlong", Factor = 1 / 0.004970960)]
    [UnitDefinition("ch", "chain", Factor = 1 / 0.049710)]
    [UnitDefinition("rd", "rod", Factor = 1 / 198D)]
    [UnitDefinition("pole", "pole", Factor = 1 / 0.19883878151594686)]
    [UnitDefinition("perch", "perch", Factor = 1 / 0.19883878151594686)]
    [UnitDefinition("fathom", "fathom", Factor = 1 / 0.5464480874)]
    [UnitDefinition("yd", "yard", Factor = 0.9144)]
    [UnitDefinition("ft", "foot", Factor = 0.3048)]
    [UnitDefinition("h", "hand", Factor = 1 / 9.842519685)]
    [UnitDefinition("in", "inch", Factor = 0.0254)]
    [UnitDefinition("nmi", "nautical mile", Factor = 1 / 0.0005399568035)]
    [UnitDefinition("pc", "parsec", Factor = 3.085678e+16)]
    [UnitDefinition("ly", "light-year", Factor = 9460730472580800)]
    [UnitDefinition("AU", "astronomical unit", Factor = 149598072995)]
    internal class LengthMetadata : QuantityMetadataBase<Length, LengthUnit, LengthMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => Array.Empty<Expression<Func<QuantityContainer, double>>>();

        public override SIDimensions Dimensions => new SIDimensions { Length = 1 };
        public override string SI => "m";

        public override Length CreateQuantity(double value, string unit)
        {
            return new Length(value, (LengthUnit)unit);
        }
    }
}