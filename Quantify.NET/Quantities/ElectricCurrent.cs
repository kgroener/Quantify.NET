using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    /// <summary>
    /// Represents the quantity of electric current, the rate of flow of electrical charge per unit time. The SI unit is the ampere (A). 
    /// </summary>
    public class ElectricCurrent : Quantity<ElectricCurrent, ElectricCurrentUnit>, IQuantityMetadata<ElectricCurrent, ElectricCurrentUnit>
    {
        /// <inheritdoc />
        public ElectricCurrent(double value, ElectricCurrentUnit unit) : base(value, unit)
        {
        }

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(electricCurrent: 1);

        public static ElectricCurrent Create(double value, ElectricCurrentUnit unit)
        {
            return new ElectricCurrent(value, unit);
        }
    }
}
