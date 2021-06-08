using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("H", "henry")]
    [UnitDefinitionFromComposition(typeof(MagneticFlux), 1, typeof(ElectricCurrent), -1)]
    internal class InductanceMetadata : QuantityMetadataBase<Inductance, InductanceUnit, InductanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.MagneticFlux / c.ElectricCurrent
        };

        public override InductanceUnit SI => InductanceUnit.Henry;

        public override Inductance CreateQuantity(double value, string unit)
        {
            return new Inductance(value, (InductanceUnit)unit);
        }
    }
}