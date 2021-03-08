using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using System;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitCalculationsHelper
    {
        public delegate TQuantity CreateUnit<out TQuantity>(double newValue, string newUnit) where TQuantity : IQuantity;

        private static double GetInterval<TQuantity, TMetadata>(TQuantity a, TQuantity b, TMetadata metadata)
            where TQuantity : struct, IQuantity<TQuantity, TMetadata>
            where TMetadata : IQuantityMetadata, new()
        {
            if (a.Unit == b.Unit)
            {
                return b.Value;
            }

            if (!QuantityConversionHelper.TryGetUnitDefinition(a.Unit, metadata, out var unitDefinitionA))
            {
                throw new ArgumentException(nameof(a));
            }

            if (!QuantityConversionHelper.TryGetUnitDefinition(b.Unit, metadata, out var unitDefinitionB))
            {
                throw new ArgumentException(nameof(b));
            }

            return b.Value * (unitDefinitionB.FactorToSI / unitDefinitionA.FactorToSI);
        }

        public static TQuantity Add<TQuantity, TMetadata>(this TQuantity a, TQuantity b, TMetadata metadata, CreateUnit<TQuantity> createUnit)
            where TQuantity : struct, IQuantity<TQuantity, TMetadata>
            where TMetadata : IQuantityMetadata, new()
        {
            return createUnit(a.Value + GetInterval(a, b, metadata), a.Unit);
        }

        public static TQuantity Subtract<TQuantity, TMetadata>(this TQuantity a, TQuantity b, TMetadata metadata, CreateUnit<TQuantity> createUnit)
            where TQuantity : struct, IQuantity<TQuantity, TMetadata>
            where TMetadata : IQuantityMetadata, new()
        {
            return createUnit(a.Value - GetInterval(a, b, metadata), a.Unit);
        }
    }
}