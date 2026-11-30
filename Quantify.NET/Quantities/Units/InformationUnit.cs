using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Numerics;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Contracts;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of (digital) information.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record InformationUnit
    {
        /// <summary>
        /// Represents 1 bit, the base unit of information.
        /// </summary>
        [Prefixable]
        public static InformationUnit Bit { get; } = new InformationUnit("b", "bit", 1, true);

        /// <summary>
        /// Represents a nibble, equal to 4 bits
        /// </summary>
        public static InformationUnit Nibble { get; } = new InformationUnit("nibble", "nibble", 4, false);

        /// <summary>
        /// Represents a byte, equal to 8 bits
        /// </summary>
        [Prefixable]
        public static InformationUnit Byte { get; } = new InformationUnit("B", "byte", 8, true);

        /// <summary>
        /// Represents an octet, an unambiguous sequence of exactly 8 bits (IEC 80000-13).
        /// </summary>
        [Prefixable]
        public static InformationUnit Octet { get; } = new InformationUnit("o", "octet", 8, true);

        /// <summary>
        /// Represents a shannon, the unit of information content based on the binary logarithm, equal to 1 bit (IEC 80000-13).
        /// </summary>
        public static InformationUnit Shannon { get; } = new InformationUnit("Sh", "shannon", 1, false);

        /// <summary>
        /// Represents a natural unit of information, the unit of information content based on the natural logarithm, equal to 1/ln(2) bits (IEC 80000-13).
        /// </summary>
        public static InformationUnit Nat { get; } = new InformationUnit("nat", "natural unit of information", Rational128.Log2(Rational128.E), false);

        /// <summary>
        /// Represents a hartley, the unit of information content based on the decimal logarithm, equal to log2(10) bits (IEC 80000-13).
        /// </summary>
        public static InformationUnit Hartley { get; } = new InformationUnit("Hart", "hartley", Rational128.Log2(10), false);

        /// <summary>
        /// Gets the kibi binary prefix builder. Applies a factor of 2^10 to the unit.
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Kibi => new BinaryPrefixBuilder("Ki", "kibi", 10);

        /// <summary>
        /// Gets the mebi binary prefix. Applies a factor of 2^20 to the unit.
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Mebi => new BinaryPrefixBuilder("Mi", "mebi", 20);

        /// <summary>
        /// Gets the gibi binary prefix. Applies a factor of 2^30 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Gibi => new BinaryPrefixBuilder("Gi", "gibi", 30);

        /// <summary>
        /// Gets the tebi binary prefix. Applies a factor of 2^40 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Tebi => new BinaryPrefixBuilder("Ti", "tebi", 40);

        /// <summary>
        /// Gets the pebi binary prefix. Applies a factor of 2^50 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Pebi => new BinaryPrefixBuilder("Pi", "pebi", 50);

        /// <summary>
        /// Gets the exbi binary prefix. Applies a factor of 2^60 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Exbi => new BinaryPrefixBuilder("Ei", "exbi", 60);

        /// <summary>
        /// Gets the zebi binary prefix. Applies a factor of 2^70 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Zebi => new BinaryPrefixBuilder("Zi", "zebi", 70);

        /// <summary>
        /// Gets the yobi binary prefix. Applies a factor of 2^80 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Yobi => new BinaryPrefixBuilder("Yi", "yobi", 80);

        /// <summary>
        /// Gets the ribi binary prefix. Applies a factor of 2^90 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Ribi => new BinaryPrefixBuilder("Ri", "ribi", 90);

        /// <summary>
        /// Gets the qubi binary prefix. Applies a factor of 2^100 to the unit
        /// </summary>
        [UnitContainer]
        public static BinaryPrefixBuilder Qubi => new BinaryPrefixBuilder("Qi", "qubi", 100);

        /// <inheritdoc />
        public static InformationUnit SIBaseUnit { get; } = Bit;
        /// <inheritdoc />
        public static InformationUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(other: 1);

        /// <summary>
        /// Builder for binary prefixes
        /// </summary>
        public readonly struct BinaryPrefixBuilder : IPrefixableInformationUnits<InformationUnit>
        {
            private readonly string _prefix;
            private readonly string _name;
            private readonly Rational128 _factor;

            internal BinaryPrefixBuilder(string prefix, string name, int power)
            {
                _prefix = prefix;
                _name = name;
                _factor = Rational128.Pow(2, power);
            }

            /// <inheritdoc />
            public InformationUnit Bit => GetOrAdd(InformationUnit.Bit);

            /// <inheritdoc />
            public InformationUnit Byte => GetOrAdd(InformationUnit.Byte);

            /// <inheritdoc />
            public InformationUnit Octet => GetOrAdd(InformationUnit.Octet);

            // Cached so every access returns the same instance and the unit is known when parsing.
            private InformationUnit GetOrAdd(InformationUnit unit)
            {
                var prefixName = _name;
                var name = $"{_name}{unit.Name}";
                var factor = _factor * unit.FactorToBase;
                return InformationUnit.GetOrAdd($"{_prefix}{unit.Abbreviation}", abr =>
                {
                    var prefixedUnit = new InformationUnit(abr, name, factor, false);
                    ((IUnit)prefixedUnit).InitializeNameParts(new PrefixedUnitName(prefixName, unit));
                    return prefixedUnit;
                });
            }
        }
    }
}
