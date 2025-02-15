using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities
{
    public class Length : Quantity<Length, LengthUnit>, IQuantityMetadata<Length, LengthUnit>
    {
        public Length(double value, LengthUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new() { Length = 1 };

        public static LengthUnit[] Units => LengthUnit.Units;

        public static Length Create(double value, LengthUnit unit)
        {
            return new Length(value, unit);
        }

        public static Length Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out Length result)
        {
            return TryParseInternal(s, provider, out result);
        }
    }
}
