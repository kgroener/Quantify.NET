using Quantify.NET.Contracts;
using Quantify.NET.Quantities.Units.Base;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Quantify.NET.Quantities.Units.MassFlowUnit;

namespace Quantify.NET.Quantities.Units
{
    public record MassFlowUnit : PrefixableUnit<MassFlowUnit, MassFlow, MassFlowUnitBuilder>, IUnitMetadata<MassFlowUnit>
    {
        public MassFlowUnit(string abbreviation, string name, double factorToBase, bool isPrefixAllowed) : base(abbreviation, name, factorToBase, isPrefixAllowed)
        {
        }

        public static MassFlowUnit BaseUnit => Kilo.Gram.Per.Second;

        public static MassFlowUnit[] Units => throw new NotImplementedException();

        public static bool TryParse([NotNullWhen(true)] string s, IFormatProvider provider, [MaybeNullWhen(false)] out MassFlowUnit result)
        {
            throw new NotImplementedException();
        }

        public static MassFlowUnit Parse(string s, IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        protected override MassFlowUnit Create(string abbreviation, string name, double factor, bool isPrefixAllowed)
        {
            throw new NotImplementedException();
        }

        public class MassFlowUnitBuilder : IPrefixedUnitBuilder<MassFlowUnitBuilder>
        {
            private readonly UnitPrefix _prefix;

            private MassFlowUnitBuilder(UnitPrefix prefix)
            {
                _prefix = prefix;
            }

            public MassUnit Gram => MassUnit.Gram.GetPrefixedUnit(_prefix);


            public static MassFlowUnitBuilder Create(UnitPrefix prefix)
            {
                return new MassFlowUnitBuilder(prefix);
            }
        }
    }
}
