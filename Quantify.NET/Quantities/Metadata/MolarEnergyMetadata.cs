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
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(AmountOfSubstance), -1)]
    internal class MolarEnergyMetadata : QuantityMetadataBase<MolarEnergy, MolarEnergyUnit, MolarEnergyMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.Energy() / c.AmountOfSubstance()
        };

        public override MolarEnergyUnit SI => MolarEnergyUnit.Joule.Per.Mole;

        public override MolarEnergy CreateQuantity(double value, string unit)
        {
            return new MolarEnergy(value, MolarEnergyUnit.Parse(unit));
        }
    }
}