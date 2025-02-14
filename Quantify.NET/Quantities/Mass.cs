using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public class Mass : Quantity<Mass, MassUnit>, IQuantityMetadata<Mass, MassUnit>
    {
        /// <inheritdoc />
        public Mass(double value, MassUnit unit) : base(value, unit)
        {
        }

        /// <inheritdoc />
        public static MassUnit[] Units => MassUnit.Units;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new()
        {
            Mass = 1,
        };

        /// <inheritdoc />
        public static Mass Parse(string s, IFormatProvider provider)
        {
           return ParseInternal(s, provider);
        }

        /// <inheritdoc />
        public static bool TryParse(string s, IFormatProvider provider, [MaybeNullWhen(false)] out Mass result)
        {
           return TryParseInternal(s, provider, out result);

        }

        public static Mass Create(double value, MassUnit unit)
        {
            return new Mass(value, unit);
        }
    }
}
