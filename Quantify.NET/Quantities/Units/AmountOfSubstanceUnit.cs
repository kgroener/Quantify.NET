using Quantify.NET.Numerics;
using System;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    ///    The amount of substance is a standard measurement of the number of entities (usually atoms or molecules) in a sample.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record AmountOfSubstanceUnit
    {
        /// <summary>
        ///     The mole (mol) is the base unit of amount of substance in the International System of Units (SI). One mole is
        ///     defined as exactly 6.02214076×10^23 elementary entities, which can be atoms, molecules, ions or other particles.
        ///     The number of particles in a mole is the Avogadro constant.
        /// </summary>
        [Prefixable]
        public static AmountOfSubstanceUnit Mole { get; } = new("mol", "mole", 1, true);

        /// <summary>
        ///     The pound-mole (lb-mol) is an imperial or US customary unit of amount of substance.
        /// </summary>
        public static AmountOfSubstanceUnit PoundMole { get; } = new("lb-mol", "pound-mole", new Rational128(45359237, 100000), false);

        /// <summary>
        ///     The Avogadro number is the number of atoms, ions, or molecules in one mole of a substance.
        /// </summary>
        public const double AvogadroConstant = 6.02214076E+23;

        /// <summary>
        /// The base unit of amount of substance is the mole (mol).
        /// </summary>
        public static AmountOfSubstanceUnit SIBaseUnit { get; } = Mole;

        /// <summary>
        /// The base unit of amount of substance is the mole (mol).
        /// </summary>
        public static AmountOfSubstanceUnit BaseUnit { get; } = SIBaseUnit;


        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(amountOfSubstance: 1);
    }
}
