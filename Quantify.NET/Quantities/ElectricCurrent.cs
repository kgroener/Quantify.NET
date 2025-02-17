using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
        public static ElectricCurrentUnit[] Units => ElectricCurrentUnit.Units;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new()
        {
            ElectricCurrent = 1,
        };

        public static ElectricCurrent Create(double value, ElectricCurrentUnit unit)
        {
            return new ElectricCurrent(value, unit);
        }
    }
}
