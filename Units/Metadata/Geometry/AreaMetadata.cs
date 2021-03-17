using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Geometry
{
    internal class AreaMetadata : QuantityMetadataBase<Area, AreaUnit, AreaMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length^2
        };

        public override SIDimensions Dimensions => new SIDimensions { Length = 2 };

        public override string SI => "m^2";

        //protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        //{
        //    return Length.Units.ToDictionary(
        //        k => $"{k}^2",
        //        k => new Lazy<UnitDefinition>(() => new UnitDefinition(
        //            $"{Length.Metadata.Units[k].Value.FullName} squared",
        //            Math.Pow(Length.Metadata.Units[k].Value.FactorToSI, 2),
        //            flags: Length.Metadata.Units[k].Value.Flags))
        //    );
        //}
    }
}