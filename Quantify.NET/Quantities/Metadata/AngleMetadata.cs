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
    [UnitDefinition("rad", "radian", AllowPrefixes = true)]
    [UnitDefinition("deg", "degree", Factor = Math.PI / 180, AllowPrefixes = true)]
    [UnitDefinition("°", "degree", Alias = "deg", AllowPrefixes = true)]
    [UnitDefinition("turn", "turn", Factor = Math.PI * 2)]
    [UnitDefinition("grad", "gradian", Factor = Math.PI / 200, AllowPrefixes = true)]
    [UnitDefinition("'", "arcminute", Factor = Math.PI / (180 * 60))]
    [UnitDefinition("am", "arcminute", AllowPrefixes = true, Alias = "'")]
    [UnitDefinition("\"", "arcsecond", Factor = Math.PI / (180 * 3600))]
    [UnitDefinition("as", "arcsecond", AllowPrefixes = true, Alias = "\"")]

    internal class AngleMetadata : QuantityMetadataBase<Angle, AngleUnit, AngleMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions =>
            new Expression<Func<QuantityContainer, double>>[]
            {
                (c) => c.Length() / c.Length()
            };

        public override AngleUnit SI => AngleUnit.Radian;
        public override Angle CreateQuantity(double value, string unit)
        {
            return new Angle(value, AngleUnit.Parse(unit));
        }
    }
}
