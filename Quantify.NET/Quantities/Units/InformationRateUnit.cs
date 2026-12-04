using Quantify.NET.Attributes;
using Quantify.NET.Globalization;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System.Diagnostics.CodeAnalysis;
using CompositeInformationRateUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
    Quantify.NET.Quantities.Units.InformationUnit,
    Quantify.NET.Quantities.Units.TimeUnit, 
    Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.InformationUnit,
        Quantify.NET.Quantities.Units.InformationRateUnit>>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Represents a unit of (digital) information rate.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record InformationRateUnit : ICompositeUnit<InformationUnit, TimeUnit>,
        InformationUnit.IStaticInformationUnits<CompositeInformationRateUnitBuilder>
    {
        
        /// <inheritdoc />
        public static InformationRateUnit SIBaseUnit { get; } = Bit.Per.Second;
        /// <inheritdoc />
        public static InformationRateUnit BaseUnit { get; } = SIBaseUnit;

        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(other: 1, time: -1);

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Bit => InformationUnit.Bit;

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Byte => InformationUnit.Byte;

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Nibble => InformationUnit.Nibble;

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Octet => InformationUnit.Octet;

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Shannon => InformationUnit.Shannon;

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Nat => InformationUnit.Nat;

        /// <inheritdoc/>
        public static CompositeInformationRateUnitBuilder Hartley => InformationUnit.Hartley;

        /// <summary>
        /// Gets the kibi binary prefix builder. Applies a factor of 2^10 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Kibi => new(InformationUnit.Kibi);

        /// <summary>
        /// Gets the mebi binary prefix builder. Applies a factor of 2^20 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Mebi => new(InformationUnit.Mebi);

        /// <summary>
        /// Gets the gibi binary prefix builder. Applies a factor of 2^30 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Gibi => new(InformationUnit.Gibi);

        /// <summary>
        /// Gets the tebi binary prefix builder. Applies a factor of 2^40 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Tebi => new(InformationUnit.Tebi);

        /// <summary>
        /// Gets the pebi binary prefix builder. Applies a factor of 2^50 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Pebi => new(InformationUnit.Pebi);

        /// <summary>
        /// Gets the exbi binary prefix builder. Applies a factor of 2^60 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Exbi => new(InformationUnit.Exbi);

        /// <summary>
        /// Gets the zebi binary prefix builder. Applies a factor of 2^70 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Zebi => new(InformationUnit.Zebi);

        /// <summary>
        /// Gets the yobi binary prefix builder. Applies a factor of 2^80 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Yobi => new(InformationUnit.Yobi);

        /// <summary>
        /// Gets the ribi binary prefix builder. Applies a factor of 2^90 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Ribi => new(InformationUnit.Ribi);

        /// <summary>
        /// Gets the qubi binary prefix builder. Applies a factor of 2^100 to the information unit.
        /// </summary>
        public static BinaryPrefixBuilder Qubi => new(InformationUnit.Qubi);

        /// <inheritdoc/>
        public static InformationRateUnit CreateFrom(InformationUnit information, TimeUnit time)
        {
            return GetOrAddComposite(information, time, static (informationUnit, timeUnit) =>
            {
                var abbreviation = $"{informationUnit.Abbreviation}·{timeUnit.Abbreviation}⁻¹";
                return GetOrAdd(
                    abbreviation,
                    abr => UnitName.Of(informationUnit).Per(timeUnit).Build(unitName => new InformationRateUnit(
                        abr,
                        unitName,
                        informationUnit.FactorToBase / timeUnit.FactorToBase, 
                        false)));
            });
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out InformationUnit? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            return TryGetComponents<InformationUnit, TimeUnit>(out unit1, out unit2);
        }

        static ICompositeUnit<InformationUnit, TimeUnit> ICompositeUnit<InformationUnit, TimeUnit>.CreateFrom(InformationUnit unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        public partial class CompositeUnitBuilderExtended<TSelf, TUnitIn, TCompositeUnit> :
            InformationUnit.IBaseInformationUnits<CompositeInformationRateUnitBuilder>
        {
            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Nibble => InformationUnit.Nibble.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Shannon => InformationUnit.Shannon.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Nat => InformationUnit.Nat.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Hartley => InformationUnit.Hartley.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Bit => InformationUnit.Bit.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Byte => InformationUnit.Byte.GetPrefixedUnit(_prefix);

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Octet => InformationUnit.Octet.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableInformationRateUnits<out TCompositeUnit> : 
            InformationUnit.IPrefixableInformationUnits<CompositeInformationRateUnitBuilder>
        {
        }

        /// <summary>
        /// Builder for binary prefixed information rate units (e.g. <c>InformationRateUnit.Mebi.Byte.Per.Second</c>).
        /// </summary>
        public readonly struct BinaryPrefixBuilder : InformationUnit.IPrefixableInformationUnits<CompositeInformationRateUnitBuilder>
        {
            private readonly InformationUnit.BinaryPrefixBuilder _prefix;

            internal BinaryPrefixBuilder(InformationUnit.BinaryPrefixBuilder prefix)
            {
                _prefix = prefix;
            }

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Bit => _prefix.Bit;

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Byte => _prefix.Byte;

            /// <inheritdoc />
            public CompositeInformationRateUnitBuilder Octet => _prefix.Octet;
        }
    }
}
