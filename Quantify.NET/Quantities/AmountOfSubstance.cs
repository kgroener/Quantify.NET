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
    /// Represents the quantity of amount of substance, the number of particles in a sample. The SI unit is the mole (mol).
    /// </summary>
    public sealed class AmountOfSubstance : Quantity<AmountOfSubstance, AmountOfSubstanceUnit>, IQuantityMetadata<AmountOfSubstance, AmountOfSubstanceUnit>
    {
        public AmountOfSubstance(double value, AmountOfSubstanceUnit unit) : base(value, unit)
        {
        }

        public static Dimensions Dimensions { get; } = new Dimensions { AmountOfSubstance = 1 };

        public static AmountOfSubstanceUnit[] Units => AmountOfSubstanceUnit.Units;

        public static AmountOfSubstance Create(double value, AmountOfSubstanceUnit unit)
        {
            return new AmountOfSubstance(value, unit);
        }
    }
}
