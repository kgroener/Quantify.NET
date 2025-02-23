using Quantify.NET.Quantities.Units.Base.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base.Composition
{
    public abstract class PrefixedCompositeUnitBuilder<TPrefixableUnit, TPrefixableUnits>
        where TPrefixableUnit : IUnitMetadata<TPrefixableUnit>
    {
        public TPrefixableUnits Yotta => Create(MetricUnitPrefix.Yotta);
        public TPrefixableUnits Zetta => Create(MetricUnitPrefix.Zetta);
        public TPrefixableUnits Exa => Create(MetricUnitPrefix.Exa);
        public TPrefixableUnits Peta => Create(MetricUnitPrefix.Peta);
        public TPrefixableUnits Tera => Create(MetricUnitPrefix.Tera);
        public TPrefixableUnits Giga => Create(MetricUnitPrefix.Giga);
        public TPrefixableUnits Mega => Create(MetricUnitPrefix.Mega);
        public TPrefixableUnits Kilo => Create(MetricUnitPrefix.Kilo);
        public TPrefixableUnits Hecto => Create(MetricUnitPrefix.Hecto);
        public TPrefixableUnits Deca => Create(MetricUnitPrefix.Deca);
        public TPrefixableUnits Deci => Create(MetricUnitPrefix.Deci);
        public TPrefixableUnits Centi => Create(MetricUnitPrefix.Centi);
        public TPrefixableUnits Milli => Create(MetricUnitPrefix.Milli);
        public TPrefixableUnits Micro => Create(MetricUnitPrefix.Micro);
        public TPrefixableUnits Nano => Create(MetricUnitPrefix.Nano);
        public TPrefixableUnits Pico => Create(MetricUnitPrefix.Pico);
        public TPrefixableUnits Femto => Create(MetricUnitPrefix.Femto);
        public TPrefixableUnits Atto => Create(MetricUnitPrefix.Atto);
        public TPrefixableUnits Zepto => Create(MetricUnitPrefix.Zepto);
        public TPrefixableUnits Yocto => Create(MetricUnitPrefix.Yocto);

        public abstract TPrefixableUnits Create(MetricUnitPrefix prefix);
    }
}
