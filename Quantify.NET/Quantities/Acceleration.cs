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
    public class Acceleration : Quantity<Acceleration, AccelerationUnit>, IQuantityMetadata<Acceleration, AccelerationUnit>
    {
        public Acceleration(double value, AccelerationUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new() { Length = 1, Time = -2 };

        public static AccelerationUnit[] Units => AccelerationUnit.Units;

        public static Acceleration Create(double value, AccelerationUnit unit)
        {
            return new Acceleration(value, unit);
        }

        public static Acceleration Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out Acceleration result)
        {
            return TryParseInternal(s, provider, out result);
        }
    }
}
