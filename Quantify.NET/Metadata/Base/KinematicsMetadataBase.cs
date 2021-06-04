using Quantify.NET.Contracts;
using Quantify.NET.Metadata.Contracts;
using Quantify.NET.Metadata.Models;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Reflection;

namespace Quantify.NET.Metadata.Base
{
    internal abstract class KinematicsMetadataBase<TValueWithUnit, TUnit, TQuantityMetadata> : QuantityMetadataBase<TValueWithUnit, TUnit, TQuantityMetadata>
        where TValueWithUnit : struct, IQuantity<TValueWithUnit, TUnit, TQuantityMetadata>
        where TQuantityMetadata : IQuantityMetadata, new()
        where TUnit : struct
    {
        private static readonly MethodInfo _createUnitMethod;
        private readonly int _timePower;

        static KinematicsMetadataBase()
        {
            _createUnitMethod = typeof(TUnit).GetMethod("FromUnit", BindingFlags.NonPublic | BindingFlags.Static);
        }

        protected KinematicsMetadataBase(int timePower)
        {
            SI = (TUnit)_createUnitMethod.Invoke(null, new object[] { timePower == 1 ? "m.s" : $"m.s^{timePower}" });
            _timePower = timePower;
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length*(c.Time^_timePower)
        };

        public override TUnit SI { get; }
    }
}