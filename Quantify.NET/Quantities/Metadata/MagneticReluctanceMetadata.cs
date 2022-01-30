using Quantify.NET.Quantities.Metadata.Base;
using System;
using System.Collections.Generic;
using System.Text;
using Quantify.NET.Quantities.Units;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(ElectricalInductance), -1)]
    [UnitDefinitionFromComposition(typeof(ElectricalResistance), 1, typeof(Time), 1)]
    internal class MagneticReluctanceMetadata : QuantityMetadataBase<MagneticReluctance, MagneticReluctanceUnit, MagneticReluctanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricalInductance()^-1
        };

        public override MagneticReluctanceUnit SI => MagneticReluctanceUnit.Per.Henry;

        public override MagneticReluctance CreateQuantity(double value, string unit)
        {
            return new MagneticReluctance(value, (MagneticReluctanceUnit)unit);
        }
    }
}
