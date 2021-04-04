using Quantify.NET.Contracts;
using Quantify.NET.Metadata.Contracts;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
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
            _createUnitMethod = typeof(TUnit).GetMethod("FromUnit", BindingFlags.Public | BindingFlags.Static);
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

        protected virtual Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            string fullNameTimePart;
            switch (_timePower)
            {
                case -3:
                    fullNameTimePart = "per {0} cubed";
                    break;

                case -2:
                    fullNameTimePart = "per {0} squared";
                    break;

                case -1:
                    fullNameTimePart = "per {0}";
                    break;

                case 0:
                    fullNameTimePart = string.Empty;
                    break;

                case 1:
                    fullNameTimePart = "{0}";
                    break;

                case 2:
                    fullNameTimePart = "{0} squared";
                    break;

                case 3:
                    fullNameTimePart = "{0} cubed";
                    break;

                default:
                    fullNameTimePart = _timePower < 0 ? $"per {{0}} to the {_timePower}th" : $"{{0}} to the {_timePower}th";
                    break;
            }

            return Length.Metadata.Units
                .SelectMany(l => Time.Metadata.Units.Select(t => new { Length = l, Time = t }))
                .ToDictionary(
                    k => _timePower == 1 ? $"{k.Length.Key}.{k.Time.Key}" : $"{k.Length.Key}.{k.Time.Key}^{_timePower}",
                    v => new Lazy<UnitDefinition>(() => new UnitDefinition($"{v.Length.Value.Value.Name} {string.Format(fullNameTimePart, v.Time.Value.Value.Name)}",
                        v.Length.Value.Value.FactorToSI * Math.Pow(v.Time.Value.Value.FactorToSI, _timePower),
                        flags: v.Length.Value.Value.Flags | v.Time.Value.Value.Flags | UnitMetadataFlags.IsComposedOfMultipleBaseUnits)));
        }
    }
}