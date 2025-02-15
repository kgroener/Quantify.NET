using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Diagnostics.CodeAnalysis;

namespace Quantify.NET.Quantities
{
    public class MassFlow : Quantity<MassFlow, MassFlowUnit>, IQuantityMetadata<MassFlow, MassFlowUnit>
    {
        public MassFlow(double value, MassFlowUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new Dimensions { Mass = 1, Time = -1 };

        public static MassFlowUnit[] Units => MassFlowUnit.Units;

        public static MassFlow Parse(string s, IFormatProvider provider)
        {
            return ParseInternal(s, provider);
        }

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out MassFlow result)
        {
            return TryParseInternal(s, provider, out result);
        }

        public static MassFlow Create(double value, MassFlowUnit unit)
        {
            return new MassFlow(value, unit);
        }
    }
}
