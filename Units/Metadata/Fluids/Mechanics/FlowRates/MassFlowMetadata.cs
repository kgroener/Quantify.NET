using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Fluids.Mechanics.FlowRates
{
    internal sealed class MassFlowMetadata : QuantityMetadataBase<MassFlow, MassFlowUnit, MassFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions() { Mass = 1, Time = -1 };
        public override string SI => "kg/s";

        public override MassFlow CreateQuantity(double value, string unit)
        {
            return new MassFlow(value, (MassFlowUnit)unit);
        }
    }

    internal sealed class MassFlowMetadata<TFluid> : QuantityMetadataBase<MassFlow<TFluid>, MassFlowUnit<TFluid>, MassFlowMetadata<TFluid>>
        where TFluid : IFluid, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions() { Mass = 1, Time = -1 };
        public override string SI => "kg/s";

        public override MassFlow<TFluid> CreateQuantity(double value, string unit)
        {
            return new MassFlow<TFluid>(value, (MassFlowUnit<TFluid>)unit);
        }
    }
}