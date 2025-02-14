using System;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities
{
    public class Mass : Quantity<Mass, MassUnit>, IContainUnits<Mass, MassUnit>, IQuantityDimensions, IParsable<Mass>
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
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public static bool TryParse(string s, IFormatProvider provider, out Mass result)
        {
            throw new NotImplementedException();
        }
    }
}
