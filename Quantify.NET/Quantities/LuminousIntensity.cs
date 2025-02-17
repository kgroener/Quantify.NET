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
    /// Represents the quantity of luminous intensity, the amount of light emitted in a given direction. The SI unit is the candela (cd).
    /// </summary>
    public class LuminousIntensity : Quantity<LuminousIntensity, LuminousIntensityUnit>, IQuantityMetadata<LuminousIntensity, LuminousIntensityUnit>
    {
        public LuminousIntensity(double value, LuminousIntensityUnit unit) : base(value, unit)
        {
        }
        public static Dimensions Dimensions { get; } = new Dimensions { LuminousIntensity = 1 };
        public static LuminousIntensityUnit[] Units => LuminousIntensityUnit.Units;
        public static LuminousIntensity Create(double value, LuminousIntensityUnit unit)
        {
            return new LuminousIntensity(value, unit);
        }
    }
}
