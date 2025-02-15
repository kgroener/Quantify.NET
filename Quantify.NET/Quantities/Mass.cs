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

        public static Mass Create(double value, MassUnit unit)
        {
            return new Mass(value, unit);
        }
    }
}
