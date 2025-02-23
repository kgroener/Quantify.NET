using Quantify.NET.Quantities.Base;
using Quantify.NET.Quantities.Base.Contracts;
using Quantify.NET.Quantities.SI;
using Quantify.NET.Quantities.Units;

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

        public static Dimensions Dimensions { get; } = new(amountOfSubstance: 1);

        public static AmountOfSubstance Create(double value, AmountOfSubstanceUnit unit)
        {
            return new AmountOfSubstance(value, unit);
        }
    }
}
