using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using System;

namespace Apocalibs.Units.Helpers
{
    internal static class UnitCalculationsHelper
    {
        public delegate TUnit CreateUnit<out TUnit>(double newValue, string newUnit) where TUnit : IValueWithUnit;

        private static double GetInterval<TUnit, TMetadata>(TUnit a, TUnit b, TMetadata metadata)
            where TUnit : struct, IValueWithUnit<TUnit, TMetadata>
            where TMetadata : IUnitMetadata, new()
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

        public static TUnit Add<TUnit, TMetadata>(this TUnit a, TUnit b, TMetadata metadata, CreateUnit<TUnit> createUnit)
                    where TUnit : struct, IValueWithUnit<TUnit, TMetadata>
            where TMetadata : IUnitMetadata, new()
        {
            return createUnit(a.Value + GetInterval(a, b, metadata), a.Unit);
        }

        public static TUnit Subtract<TUnit, TMetadata>(this TUnit a, TUnit b, TMetadata metadata, CreateUnit<TUnit> createUnit)
            where TUnit : struct, IValueWithUnit<TUnit, TMetadata>
            where TMetadata : IUnitMetadata, new()
        {
            return createUnit(a.Value - GetInterval(a, b, metadata), a.Unit);
        }
    }
}