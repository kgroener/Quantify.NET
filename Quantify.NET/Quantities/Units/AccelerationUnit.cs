using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Powers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units
{
    public sealed record AccelerationUnit : 
        Unit<AccelerationUnit, Acceleration>, 
        IUnitMetadata<AccelerationUnit>,
        ICompositeUnit<AccelerationUnit, LengthUnit, One, TimeUnit, Inverse<Squared>>
    {
        public AccelerationUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static AccelerationUnit BaseUnit => throw new NotImplementedException();

        public static AccelerationUnit[] Units => throw new NotImplementedException();

        public static AccelerationUnit Create(LengthUnit unit1, TimeUnit unit2)
        {
            throw new NotImplementedException();
        }

        protected override AccelerationUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            throw new NotImplementedException();
        }

        public class PrefixedAccelerationUnitBuilder : IPrefixedUnitBuilder<PrefixedMassFlowUnitBuilder>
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
