using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(AmountOfSubstance), 1, typeof(Volume), -1)]
    internal class MolarConcentrationMetadata : QuantityMetadataBase<MolarConcentration, MolarConcentrationUnit, MolarConcentrationMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.AmountOfSubstance() / c.Volume()
        };

        public override MolarConcentrationUnit SI => MolarConcentrationUnit.Mole.Per.MeterCubed;

        public override MolarConcentration CreateQuantity(double value, string unit)
        {
            return new MolarConcentration(value, MolarConcentrationUnit.Parse(unit));
        }
    }
}