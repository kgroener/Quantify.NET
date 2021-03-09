using System;
using System.Collections.Generic;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;

namespace Apocalibs.Units.Metadata.Fluids.Properties
{
    internal class DensityMetadata : QuantityMetadataBase<Density, DensityMetadata>
    {
        public override SIDimensions Dimensions => new SIDimensions() {Length = -3, Mass = 1};
        public override string SI => "kg/m^3";
        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            throw new NotImplementedException();
        }
    }
}
