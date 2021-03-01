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

            if (!UnitHelper.TryGetBaseUnit(a.Unit, metadata, out var prefixA, out var baseUnitA))
            {
                throw new ArgumentException(nameof(a));
            }

            if (!UnitHelper.TryGetBaseUnit(b.Unit, metadata, out var prefixB, out var baseUnitB))
            {
                throw new ArgumentException(nameof(b));
            }

            if (baseUnitA == baseUnitB)
            {
                return b.Value * (prefixB / prefixA);
            }

            var metadataA = metadata.Units[baseUnitA].Value;
            var metadataB = metadata.Units[baseUnitB].Value;

            if (metadataA.Interval.HasValue || metadataB.Interval.HasValue)
            {
                return b.Value * (prefixB / prefixA) * ((metadataA.Interval ?? 1) / (metadataB.Interval ?? 1));
            }

            return b.AsUnit(a.Unit).Value;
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