using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.FluidMechanics;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Quantify.NET.Metadata
{
    internal sealed class MassFlowMetadata : QuantityMetadataBase<MassFlow, MassFlowUnit, MassFlowMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Time
        };

        public override string SI => "kg/s";

        public override MassFlow CreateQuantity(double value, string unit)
        {
            return new MassFlow(value, (MassFlowUnit)unit);
        }
    }

    internal sealed class MassFlowMetadata<TFluid> : QuantityMetadataBase<Quantities.MassFlow<TFluid>, MassFlowUnit<TFluid>, MassFlowMetadata<TFluid>>
        where TFluid : IFluid, new()
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Mass / c.Time
        };

        public override string SI => "kg/s";

        public override Quantities.MassFlow<TFluid> CreateQuantity(double value, string unit)
        {
            return new Quantities.MassFlow<TFluid>(value, (MassFlowUnit<TFluid>)unit);
        }
    }
}