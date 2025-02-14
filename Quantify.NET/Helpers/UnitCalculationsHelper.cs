//using System;
//using Quantify.NET.Contracts;

//namespace Quantify.NET.Helpers
//{
//    internal static class UnitCalculationsHelper
//    {
//        public delegate TQuantity CreateUnit<out TQuantity>(double newValue, string newUnit) where TQuantity : IQuantity;

//        private static double GetInterval<TQuantity, TUnit, TMetadata>(TQuantity a, TQuantity b, TMetadata metadata)
//            where TQuantity : struct, IQuantity<TQuantity, TUnit, TMetadata>
//            where TMetadata : IQuantityMetadata, new()
//            where TUnit : struct
//        {
//            if (a.Unit == b.Unit)
//            {
//                return b.Value;
//            }

//            if (!QuantityConversionHelper.TryGetUnitDefinition(a.Unit, metadata, out var unitDefinitionA) || unitDefinitionA.LogarithmicScale.HasValue)
//            {
//                throw new ArgumentException(nameof(a));
//            }

//            if (!QuantityConversionHelper.TryGetUnitDefinition(b.Unit, metadata, out var unitDefinitionB) || unitDefinitionB.LogarithmicScale.HasValue)
//            {
//                throw new ArgumentException(nameof(b));
//            }

//            return b.Value * (unitDefinitionB.FactorToSI / unitDefinitionA.FactorToSI);
//        }

//        public static TQuantity Add<TQuantity, TUnit, TMetadata>(this TQuantity a, TQuantity b, TMetadata metadata, CreateUnit<TQuantity> createUnit)
//            where TQuantity : struct, IQuantity<TQuantity, TUnit, TMetadata>
//            where TMetadata : IQuantityMetadata, new()
//            where TUnit : struct
//        {
//            return createUnit(a.Value + GetInterval<TQuantity, TUnit, TMetadata>(a, b, metadata), a.Unit);
//        }

//        public static TQuantity Subtract<TQuantity, TUnit, TMetadata>(this TQuantity a, TQuantity b, TMetadata metadata, CreateUnit<TQuantity> createUnit)
//            where TQuantity : struct, IQuantity<TQuantity, TUnit, TMetadata>
//            where TMetadata : IQuantityMetadata, new()
//            where TUnit : struct
//        {
//            return createUnit(a.Value - GetInterval<TQuantity, TUnit, TMetadata>(a, b, metadata), a.Unit);
//        }
//    }
//}