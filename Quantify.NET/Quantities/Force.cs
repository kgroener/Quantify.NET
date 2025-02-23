using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public class Force : Quantity<Force, ForceUnit>, IQuantityMetadata<Force, ForceUnit>
    {
        /// <inheritdoc />
        public Force(double value, ForceUnit unit) : base(value, unit)
        {
        }

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2);

        /// <inheritdoc />
        public static Force Create(double value, ForceUnit unit)
        {
            return new Force(value, unit);
        }
    }
}
