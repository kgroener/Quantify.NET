using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.FluidMechanics;

namespace Apocalibs.Units.Metadata.Fluids.Mechanics.FlowRates
{
    internal class MassFlowMetadata : MassFlowMetadata<UnknownFluid>
    {

    }

    internal class MassFlowMetadata<TFluid> : QuantityMetadataBase<MassFlow<TFluid>, MassFlowMetadata<TFluid>>
        where TFluid : Fluid, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Time
        };

        public override SIDimensions Dimensions => new SIDimensions() { Mass = 1, Time = -1 };
        public override string SI => "kg/s";
        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            throw new NotImplementedException();
        }
    }
}
