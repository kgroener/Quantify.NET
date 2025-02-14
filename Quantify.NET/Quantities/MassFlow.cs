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
    public class MassFlow : Quantity<MassFlow, MassFlowUnit>, IQuantityMetadata<MassFlow, MassFlowUnit>
    {
        public MassFlow(double value, MassFlowUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions => throw new NotImplementedException();

        public static MassFlowUnit[] Units => throw new NotImplementedException();

        public static MassFlow Parse(string s, IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out MassFlow result)
        {
            throw new NotImplementedException();
        }

        public static MassFlow Create(double value, MassFlowUnit unit)
        {
            throw new NotImplementedException();
        }
    }
}
