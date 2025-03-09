using System;
using System.Diagnostics.CodeAnalysis;
using Quantify.NET.Attributes;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;
using static Quantify.NET.Quantities.Units.MassUnit;

namespace Quantify.NET.Quantities.Units
{
    /// <summary>
    /// Force is the push or pull exerted on an object to change its motion.
    /// </summary>
    [GeneratedUnit]
    public sealed partial record ForceUnit :
        ICompositeUnit<MassUnit, LengthUnit, TimeUnit>,
        ICompositeUnit<MassUnit, AccelerationUnit>, 
        IStaticMassUnits<CompositeForceUnitBuilder>
    {
        public static CompositeForceUnitBuilder Gram => MassUnit.Gram;
        public static CompositeForceUnitBuilder Ounce => MassUnit.Ounce;
        public static CompositeForceUnitBuilder Pound => MassUnit.Pound;
        public static CompositeForceUnitBuilder Ton => MassUnit.Ton;

        [Prefixable]
        public static ForceUnit Dyne { get; } = new("dyn", "dyne", 1E-5, true);
        [Prefixable]
        public static ForceUnit GramForce { get; } = new("gf", "gram-force", 0.00980665, true);
        public static ForceUnit Kip { get; } = new("kip", "kip", 4448.2216152605, false);
        [Prefixable]
        public static ForceUnit Newton { get; } = new("N", "newton", 1, true);
        [Prefixable]
        public static ForceUnit Pond { get; } = new("p", "pond", 0.00980665, true);
        public static ForceUnit Poundal { get; } = new("pdl", "poundal", 0.138254954376, false);
        public static ForceUnit PoundForce { get; } = new("lbf", "pound-force", 4.4482216152605, false);
        [Prefixable]
        public static ForceUnit Sthène { get; } = new("sn", "sthène", 1000, true);
        [Prefixable]
        public static ForceUnit TonForce { get; } = new("tf", "ton-force", 9806.65, true);

        /// <inheritdoc />
        static ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit> ICompositeUnit<IntermediateComposedUnit<MassUnit, LengthUnit>, TimeUnit>.CreateFrom(
            IntermediateComposedUnit<MassUnit, LengthUnit> unit1,
            TimeUnit unit2)
        {
            return Create(unit1.Unit1, unit1.Unit2, unit2);
        }

        public bool TryGetComponents([NotNullWhen(true)] out IntermediateComposedUnit<MassUnit, LengthUnit>? unit1, [NotNullWhen(true)] out TimeUnit? unit2)
        {
            if (TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out var unit11, out var unit12, out unit2))
            {
                unit1 = (IntermediateComposedUnit<MassUnit, LengthUnit>?)IntermediateComposedUnit<MassUnit, LengthUnit>.CreateFrom(unit11, unit12)!;
                return true;
            }

            unit1 = null;
            unit2 = null;
            return false;
        }

        static ICompositeUnit<MassUnit, AccelerationUnit> ICompositeUnit<MassUnit, AccelerationUnit>.CreateFrom(MassUnit mass, AccelerationUnit acceleration)
        {
            return Create(mass, acceleration);
        }

        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out AccelerationUnit? unit2)
        {
            return TryGetComponents<MassUnit, AccelerationUnit>(out unit1, out unit2);
        }

        /// <inheritdoc />
        static ICompositeUnit<MassUnit, LengthUnit, TimeUnit> ICompositeUnit<MassUnit, LengthUnit, TimeUnit>.CreateFrom(MassUnit unit1, LengthUnit unit2, TimeUnit unit3)
        {
            return Create(unit1, unit2, unit3);
        }

        public bool TryGetComponents([NotNullWhen(true)] out MassUnit? unit1, [NotNullWhen(true)] out LengthUnit? unit2, [NotNullWhen(true)] out TimeUnit? unit3)
        {
            return TryGetComponents<MassUnit, LengthUnit, TimeUnit>(out unit1, out unit2, out unit3);
        }

        public static Dimensions Dimensions { get; } = new(mass: 1, length: 1, time: -2);

        /// <inheritdoc />
        public static ForceUnit SIBaseUnit { get; } = Kilo.Gram.Meter.Per.Second.Squared;

        public static ForceUnit Create(MassUnit mass, LengthUnit length, TimeUnit time)
        {
            return Create(mass, AccelerationUnit.CreateFrom(length, time));
        }

        public static ForceUnit Create(MassUnit mass, AccelerationUnit acceleration)
        {
            var abbreviation = $"{mass.Abbreviation}.{acceleration.Abbreviation}";
            return GetOrAdd(
                abbreviation,
                abr => new ForceUnit(
                    abr,
                    $"{mass.Name} {acceleration.Name}",
                    mass.FactorToBase * acceleration.FactorToBase,
                    false));
        }

        public sealed partial class CompositeUnitBuilder<TUnitIn, TCompositeUnit> : 
            IBaseMassUnits<CompositeForceUnitBuilder>
        {
            public CompositeForceUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Ounce => MassUnit.Ounce.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Pound => MassUnit.Pound.GetPrefixedUnit(_prefix);
            public CompositeForceUnitBuilder Ton => MassUnit.Ton.GetPrefixedUnit(_prefix);

        }

        public partial interface IPrefixableForceUnits<out TCompositeUnit> :
            IPrefixableBaseMassUnits<CompositeForceUnitBuilder>
        {
        }
    }
}