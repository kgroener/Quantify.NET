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
    [UnitDefinition("J", "Joule")]
    [UnitDefinition("cal", "calorie", Factor = 4.184)]
    [UnitDefinition("eV", "electronvolt", Factor = 1.602176634E-19)]
    [UnitDefinition("BTU", "British thermal unit", Factor = 1055.06)]
    [UnitDefinition("erg", "erg", Factor = 1E-7)]
    [UnitDefinition("foe", "foe", Alias = "erg", Factor = 1E51)] //Fifty-one-ergs -> foe
    [UnitDefinition("B", "bethe", Alias = "foe")]
    [UnitDefinition("ft.lbf", "foot-pound", Factor = 1.3558179483314004)]
    [UnitDefinitionFromComposition(typeof(Force), 1, typeof(Length), 1)]
    internal class WorkMetadata : QuantityMetadataBase<Work, WorkUnit, WorkMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force() * c.Length(),
            (c) => c.Mass() * (c.Length()^2) * (c.Time()^-2),
            (c) => c.Pressure() * c.Volume()
        };

        public override WorkUnit SI => WorkUnit.Joule;

        public override Work CreateQuantity(double value, string unit)
        {
            return new Work(value, (WorkUnit)unit);
        }
    }
}
