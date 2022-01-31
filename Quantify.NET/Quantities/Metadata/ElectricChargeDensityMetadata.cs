using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinitionFromComposition(typeof(ElectricCharge), 1, typeof(Volume), -1)]
    internal class ElectricChargeDensityMetadata : QuantityMetadataBase<ElectricChargeDensity, ElectricChargeDensityUnit, ElectricChargeDensityMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            c => c.ElectricCharge() / c.Volume()
        };

        public override ElectricChargeDensityUnit SI => ElectricChargeDensityUnit.Coulomb.Per.MeterCubed;

        public override ElectricChargeDensity CreateQuantity(double value, string unit)
        {
            return new ElectricChargeDensity(value, (ElectricChargeDensityUnit)unit);
        }
    }
}