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
    [UnitDefinitionFromComposition(typeof(ElectricalResistance), 1)]
    internal class ImpedanceMetadata : QuantityMetadataBase<Impedance, ImpedanceUnit, ImpedanceMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[] {
            c => c.ElectricalResistance()
        };

        public override ImpedanceUnit SI => ImpedanceUnit.Ohm;

        public override Impedance CreateQuantity(double value, string unit)
        {
            return new Impedance(value, ImpedanceUnit.Parse(unit));
        }
    }
}