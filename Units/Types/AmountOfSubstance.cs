using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct AmountOfSubstance : IValueWithUnit<AmountOfSubstanceMetadata>
    {
        public AmountOfSubstance(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(AmountOfSubstance u) => u.Value;

        public static double operator ^(AmountOfSubstance u, double p) => Math.Pow(u.Value, p);
    }

    internal class AmountOfSubstanceMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<AmountOfSubstance>();
    }
}