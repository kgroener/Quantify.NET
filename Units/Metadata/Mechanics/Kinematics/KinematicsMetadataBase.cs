using Apocalibs.Units.Contracts;
using Apocalibs.Units.Metadata.Contracts;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Apocalibs.Units.Metadata.Mechanics.Kinematics
{
    internal abstract class KinematicsMetadataBase<TValueWithUnit, TQuantityMetadata> : QuantityMetadataBase<TValueWithUnit, TQuantityMetadata>
        where TValueWithUnit : struct, IQuantity<TValueWithUnit, TQuantityMetadata>
        where TQuantityMetadata : IQuantityMetadata, new()
    {
        private readonly int _timePower;

        protected KinematicsMetadataBase(int timePower)
        {
            SI = timePower == 1 ? "m.s" : $"m.s^{timePower}";
            _timePower = timePower;
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Length*(c.Time^_timePower)
        };

        public override SIDimensions Dimensions => new SIDimensions { Length = 1, Time = _timePower };

        public override string SI { get; }

        private double ConvertUnitFromSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertFromSI(value);

            var valueAsTimeSI = timeUnitPart.ConvertFromSI(1);
            return valueAsLengthSI * Math.Pow(valueAsTimeSI, _timePower);
        }

        private double ConvertUnitToSI(double value, UnitDefinition lengthUnitPart, UnitDefinition timeUnitPart)
        {
            var valueAsLengthSI = lengthUnitPart.ConvertToSI(value);

            var valueAsTimeSI = timeUnitPart.ConvertToSI(1);
            return valueAsLengthSI * Math.Pow(valueAsTimeSI, _timePower);
        }

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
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
                    v => new Lazy<UnitDefinition>(() => new UnitDefinition($"{v.Length.Value.Value.FullName} {string.Format(fullNameTimePart, v.Time.Value.Value.FullName)}",
                        u => ConvertUnitToSI(u, v.Length.Value.Value, v.Time.Value.Value),
                        si => ConvertUnitFromSI(si, v.Length.Value.Value, v.Time.Value.Value),
                        v.Length.Value.Value.Flags | v.Time.Value.Value.Flags | UnitMetadataFlags.IsComposedOfMultipleBaseUnits)));
        }
    }
}