using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of mass flow, a measure of the mass of a substance passing per unit of time. The SI unit is the kilogram per second (kg/s).
    /// </summary>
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
