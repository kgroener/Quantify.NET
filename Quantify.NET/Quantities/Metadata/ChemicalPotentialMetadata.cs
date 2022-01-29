using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(AmountOfSubstance), -1)]
    internal class ChemicalPotentialMetadata : QuantityMetadataBase<ChemicalPotential, ChemicalPotentialUnit, ChemicalPotentialMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]{
            c => c.Energy() / c.AmountOfSubstance()
        };

        public override ChemicalPotentialUnit SI => ChemicalPotentialUnit.Joule.Per.Mole;

        public override ChemicalPotential CreateQuantity(double value, string unit)
        {
            return new ChemicalPotential(value, ChemicalPotentialUnit.Parse(unit));
        }
    }
}