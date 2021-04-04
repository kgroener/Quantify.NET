using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    [UnitDefinitionFromComposition(typeof(Mass), 1, typeof(Time), -1)]
    internal sealed class MassFlowMetadata : QuantityMetadataBase<MassFlow, MassFlowUnit, MassFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Time
        };

        public override MassFlowUnit SI => MassFlowUnit.KilogramPerSecond;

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
            (c) => c.Mass / c.Time
        };

        public override MassFlowUnit<TFluid> SI => MassFlowUnit<TFluid>.KilogramPerSecond;

        public override Quantities.MassFlow<TFluid> CreateQuantity(double value, string unit)
        {
            return new Quantities.MassFlow<TFluid>(value, (MassFlowUnit<TFluid>)unit);
        }
    }
}