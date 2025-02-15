using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public class MassFlow : Quantity<MassFlow, MassFlowUnit>, IQuantityMetadata<MassFlow, MassFlowUnit>
    {
        public MassFlow(double value, MassFlowUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new Dimensions { Mass = 1, Time = -1 };

        public static MassFlowUnit[] Units => MassFlowUnit.Units;

        public static MassFlow Create(double value, MassFlowUnit unit)
        {
            return new MassFlow(value, unit);
        }
    }
}
