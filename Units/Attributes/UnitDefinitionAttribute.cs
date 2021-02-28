using Apocalibs.Units.Contracts;
using System;

namespace Apocalibs.Units.Attributes
{
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    public class UnitDefinitionAttribute : Attribute
    {
        public UnitDefinitionAttribute(
            Type unitType,
            string unit,
            string fullName,
            string equivalentUnit,
            double factorToEquivalentUnit = 1,
            double preFactorOffset = 0,
            double postFactorOffset = 0,
            bool allowPrefixes = false)
        {
            if (!typeof(IValueWithUnit).IsAssignableFrom(unitType))
            {
                throw new ArgumentException("Unit type is not a valid IValueWithUnit", nameof(unitType));
            }

            UnitType = unitType;
            Unit = unit;
            FullName = fullName;
            UnitTo = equivalentUnit;
            Factor = factorToEquivalentUnit;
            PreOffset = preFactorOffset;
            PostOffset = postFactorOffset;
            AllowPrefixes = allowPrefixes;
        }

        public UnitDefinitionAttribute(
            Type unitType,
            string unit,
            string fullName,
            double factorToSI = 1,
            double preFactorOffset = 0,
            double postFactorOffset = 0,
            bool allowPrefixes = false)
            : this(unitType, unit, fullName, null, factorToSI, preFactorOffset, postFactorOffset, allowPrefixes)
        {
        }

        public bool AllowPrefixes { get; }
        public double Factor { get; }
        public string FullName { get; }
        public bool IsConversionToSI => string.IsNullOrEmpty(UnitTo);
        public double PostOffset { get; }
        public double PreOffset { get; }
        public string Unit { get; }
        public string UnitTo { get; }
        public Type UnitType { get; }
    }
}