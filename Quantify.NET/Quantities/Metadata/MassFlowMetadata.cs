using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.FluidMechanics;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Time), -1)]
    internal sealed class MassFlowMetadata : QuantityMetadataBase<MassFlow, MassFlowUnit, MassFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass() / c.Time()
        };

        public override MassFlowUnit SI => MassFlowUnit.Kilo.Gram.Per.Second;

        public override MassFlow CreateQuantity(double value, string unit)
        {
            return new MassFlow(value, (MassFlowUnit)unit);
        }
    }

    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Time), -1)]
    internal sealed class MassFlowMetadata<TFluid> : QuantityMetadataBase<MassFlow<TFluid>, MassFlowUnit<TFluid>, MassFlowMetadata<TFluid>>
        where TFluid : IFluid, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass() / c.Time()
        };

        public override MassFlowUnit<TFluid> SI => MassFlowUnit<TFluid>.Kilo.Gram.Per.Second;

        public override Quantities.MassFlow<TFluid> CreateQuantity(double value, string unit)
        {
            return new Quantities.MassFlow<TFluid>(value, (MassFlowUnit<TFluid>)unit);
        }
    }
}