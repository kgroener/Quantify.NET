using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using System;
using System.Diagnostics.CodeAnalysis;

using CompositeCentrifugalForceFromMassUnitBuilder =
    Quantify.NET.Quantities.Units.LengthUnit.CompositeUnitBuilder<
        Quantify.NET.Quantities.Units.MassUnit,
        Quantify.NET.Quantities.Units.AngleUnit.CompositeUnitBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
            Quantify.NET.Quantities.Units.Base.Composition.PerCompositeBuilder<
                Quantify.NET.Quantities.Units.MassUnit,
                Quantify.NET.Quantities.Units.LengthUnit,
                Quantify.NET.Quantities.Units.AngleUnit,
                Quantify.NET.Quantities.Units.TimeUnit,
                Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<
                    Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                        Quantify.NET.Quantities.Units.MassUnit,
                        Quantify.NET.Quantities.Units.LengthUnit,
                        Quantify.NET.Quantities.Units.AngleUnit>,
                    Quantify.NET.Quantities.Units.Base.Composition.SquaredUnitBuilder<
                        Quantify.NET.Quantities.Units.Base.Composition.IntermediateComposedUnit<
                            Quantify.NET.Quantities.Units.MassUnit,
                            Quantify.NET.Quantities.Units.LengthUnit,
                            Quantify.NET.Quantities.Units.AngleUnit>,
                    Quantify.NET.Quantities.Units.TimeUnit,
                    Quantify.NET.Quantities.Units.CentrifugalForceUnit>>>>>;

using CompositeCentrifugalForceUnitBuilder = Quantify.NET.Quantities.Units.AngleUnit.CompositeUnitBuilder<
    Quantify.NET.Quantities.Units.ForceUnit,
    Quantify.NET.Quantities.Units.CentrifugalForceUnit>;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Centrifugal force is a fictitious force that appears to act on an object moving in a circular path.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record CentrifugalForceUnit :
        ICompositeUnit<ForceUnit, AngleUnit>,
        ICompositeUnit<MassUnit, LengthUnit, AngleUnit, TimeUnit>,
        ForceUnit.IStaticForceUnits<CompositeCentrifugalForceUnitBuilder>,
        MassUnit.IStaticMassUnits<CompositeCentrifugalForceFromMassUnitBuilder>
    {
        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder Dyne => ForceUnit.Dyne;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder GramForce => ForceUnit.GramForce;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder Newton => ForceUnit.Newton;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder Pond => ForceUnit.Pond;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder Sthène => ForceUnit.Sthène;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder TonForce => ForceUnit.TonForce;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder Kip => ForceUnit.Kip;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder Poundal => ForceUnit.Poundal;

        /// <inheritdoc />
        public static CompositeCentrifugalForceUnitBuilder PoundForce => ForceUnit.PoundForce;

        /// <inheritdoc/>
        public static CompositeCentrifugalForceFromMassUnitBuilder Gram => MassUnit.Gram;

        /// <inheritdoc/>
        public static CompositeCentrifugalForceFromMassUnitBuilder Ton => MassUnit.Ton;

        /// <inheritdoc/>
        public static CompositeCentrifugalForceFromMassUnitBuilder Pound => MassUnit.Pound;

        /// <inheritdoc/>
        public static CompositeCentrifugalForceFromMassUnitBuilder Ounce => MassUnit.Ounce;

        /// <summary>
        /// Creates a new instance of <see cref="CentrifugalForceUnit"/> from the given force and angle units.
        /// </summary>
        /// <param name="force"></param>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static CentrifugalForceUnit CreateFrom(ForceUnit force, AngleUnit angle)
        {
            var abbreviation = $"{force.Abbreviation}.{angle.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new CentrifugalForceUnit(
                    abr,
                    $"{force.Name} {angle.Name}",
                    force.FactorToBase * angle.FactorToBase,
                    false));
        }

        /// <summary>
        /// Creates a new instance of <see cref="CentrifugalForceUnit"/> from the given mass, length, angle and time units.
        /// </summary>
        /// <param name="mass"></param>
        /// <param name="length"></param>
        /// <param name="angle"></param>
        /// <param name="time"></param>
        /// <returns></returns>
        public static CentrifugalForceUnit CreateFrom(MassUnit mass, LengthUnit length, AngleUnit angle, TimeUnit time)
        {
            var abbreviation = $"{mass.Abbreviation}.{length.Abbreviation}.{angle.Abbreviation}.{time.Abbreviation}⁻²";
            return GetOrAdd(
                abbreviation,
                abr => new CentrifugalForceUnit(
                    abr,
                    $"{mass.Name} {length.Name} {angle.Name} per {time.Name} squared",
                    mass.FactorToBase * length.FactorToBase * angle.FactorToBase / (time.FactorToBase * time.FactorToBase),
                    false));
        }


        /// <inheritdoc />
        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2, other: 1);

        /// <inheritdoc />
        public static CentrifugalForceUnit SIBaseUnit => Gram.Meter.Radian.Per.Second.Squared;

        /// <inheritdoc/>
        static ICompositeUnit<ForceUnit, AngleUnit> ICompositeUnit<ForceUnit, AngleUnit>.CreateFrom(ForceUnit unit1, AngleUnit unit2)
        {
            return CreateFrom(unit1, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out ForceUnit? unit1, [NotNullWhen(true)] out AngleUnit? unit2)
        {
            return TryGetComponents<ForceUnit, AngleUnit>(out unit1, out unit2);
        }

        /// <inheritdoc/>
        static ICompositeUnit<MassUnit, LengthUnit, AngleUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, AngleUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, AngleUnit unit3, TimeUnit unit4)
        {
            return CreateFrom(unit1, unit2, unit3, unit4);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out AngleUnit? unit3, [NotNullWhen(true)] out TimeUnit? unit4)
        {
            return TryGetComponents<MassUnit, LengthUnit, AngleUnit, TimeUnit>(out unit1, out unit2, out unit3, out unit4);
        }

        /// <inheritdoc/>
        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, AngleUnit, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, AngleUnit, TimeUnit>.CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit> unit1, AngleUnit unit2, TimeUnit unit3)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit2, unit3);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out AngleUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            if (TryGetComponents<MassUnit, LengthUnit, AngleUnit, TimeUnit>(out var unit11, out var unit12, out unit2, out unit3))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12);
                return true;
            }

            unit1 = null;
            unit2 = null;
            unit3 = null;
            return false;
        }

        /// <inheritdoc/>
        public static ICompositeUnit<IntermediateComposedUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, AngleUnit>, TimeUnit> CreateFrom(IntermediateComposedUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, AngleUnit> unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1.Unit1, unit1.Unit1.Unit2, unit1.Unit2, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, AngleUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            throw new NotSupportedException();
        }

        /// <inheritdoc/>
        public static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit, AngleUnit>, TimeUnit> CreateFrom(IntermediateComposedUnit<MassUnit, LengthUnit, AngleUnit> unit1, TimeUnit unit2)
        {
            return CreateFrom(unit1.Unit1, unit1.Unit2, unit1.Unit3, unit2);
        }

        /// <inheritdoc/>
        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit, AngleUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            throw new NotSupportedException();
        }

        public partial class CompositeUnitBuilderBase<TSelf, TUnitIn, TCompositeUnit> :
            ForceUnit.IBaseForceUnits<CompositeCentrifugalForceUnitBuilder>,
            MassUnit.IBaseMassUnits<CompositeCentrifugalForceFromMassUnitBuilder>
        {
            /// <inheritdoc/>
            public CompositeCentrifugalForceFromMassUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceFromMassUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceFromMassUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceFromMassUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder Kip => ForceUnit.Kip.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder Poundal => ForceUnit.Poundal.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder PoundForce => ForceUnit.PoundForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder Dyne => ForceUnit.Dyne.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder GramForce => ForceUnit.GramForce.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder Newton => ForceUnit.Newton.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder Pond => ForceUnit.Pond.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder Sthène => ForceUnit.Sthène.GetPrefixedUnit(_prefix);

            /// <inheritdoc/>
            public CompositeCentrifugalForceUnitBuilder TonForce => ForceUnit.TonForce.GetPrefixedUnit(_prefix);
        }

        public partial interface IPrefixableCentrifugalForceUnits<out TCompositeUnit> :
            ForceUnit.IPrefixableBaseForceUnits<CompositeCentrifugalForceUnitBuilder>,
            MassUnit.IPrefixableBaseMassUnits<CompositeCentrifugalForceFromMassUnitBuilder>
        {


        }
    }
}
