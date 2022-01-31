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
    [UnitDefinition("J", "Joule", AllowPrefixes = true)]
    [UnitDefinition("cal", "calorie", Factor = 4.184, AllowPrefixes = true)]
    [UnitDefinition("eV", "electronvolt", Factor = 1.602176634E-19, AllowPrefixes = true)]
    [UnitDefinition("BTU", "British thermal unit", Factor = 1055.06)]
    [UnitDefinition("erg", "erg", Factor = 1E-7)]
    [UnitDefinition("foe", "foe", Alias = "erg", Factor = 1E51)] //Fifty-one-ergs -> foe
    [UnitDefinition("B", "bethe", Alias = "foe")]
    [UnitDefinition("ft.lbf", "foot-pound", Factor = 1.3558179483314004)]
    [UnitDefinitionFromComposition(typeof(Force), 1, typeof(Length), 1)]
    internal class EnergyMetadata : QuantityMetadataBase<Energy, EnergyUnit, EnergyMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force() * c.Length(),
            (c) => c.Mass() * (c.Length()^2) * (c.Time()^-2),
            (c) => c.Pressure() * c.Volume()
        };

        public override EnergyUnit SI => EnergyUnit.Joule;

        public override Energy CreateQuantity(double value, string unit)
        {
            return new Energy(value, (EnergyUnit)unit);
        }
    }
}
