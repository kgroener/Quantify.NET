using Microsoft.Win32.SafeHandles;
using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Powers;
using System;
using static Quantify.NET.Quantities.Units.MassFlowUnit;
using CompositeMassFlowUnitBuilder = Quantify.NET.Quantities.Units.Base.Composition.CompositeUnitBuilder<
            Quantify.NET.Quantities.Units.MassUnit,
            Quantify.NET.Quantities.Units.Base.Powers.One,
            Quantify.NET.Quantities.Units.MassUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.Base.None, Quantify.NET.Quantities.Units.Base.Powers.One, Quantify.NET.Quantities.Units.MassUnit>,
            Quantify.NET.Quantities.Units.TimeUnit,
            Quantify.NET.Quantities.Units.Base.Powers.Inverse,
            Quantify.NET.Quantities.Units.TimeUnit.CompositeUnitBuilder<Quantify.NET.Quantities.Units.MassUnit, Quantify.NET.Quantities.Units.Base.Powers.One, Quantify.NET.Quantities.Units.MassFlowUnit>>;

namespace Quantify.NET.Quantities.Units
{
    public sealed record MassFlowUnit :
        PrefixableUnit<MassFlowUnit, MassFlow, PrefixedMassFlowUnitBuilder>, 
        IUnitMetadata<MassFlowUnit>, 
        ICompositeUnit<MassFlowUnit, MassUnit, One, TimeUnit, Inverse>
    {
        public MassFlowUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram;

        public static MassFlowUnit BaseUnit => Kilo.Gram.Per.Second;

        public static MassFlowUnit[] Units { get; } = GenerateUnits();

        public static MassFlowUnit Create(MassUnit unit1, TimeUnit unit2)
        {
            return new MassFlowUnit($"{unit1.Abbreviation}/{unit2.Abbreviation}", $"{unit1.Name} per {unit2.Name}", unit1.FactorToBase / unit2.FactorToBase, false);
        }

        protected override MassFlowUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            return new MassFlowUnit(abbreviation, name, factor, isPrefixAllowed);
        }

        public class PrefixedMassFlowUnitBuilder : IPrefixedUnitBuilder<PrefixedMassFlowUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private PrefixedMassFlowUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public CompositeMassFlowUnitBuilder Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);


            public static PrefixedMassFlowUnitBuilder Create(UnitPrefix prefix)
            {
                return new PrefixedMassFlowUnitBuilder(prefix);
            }
        }
    }
}
