using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct Current : IValueWithUnit<CurrentMetadata>
    {
        public Current(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Current u) => u.Value;

        public static double operator ^(Current u, double p) => Math.Pow(u.Value, p);
    }

    internal class CurrentMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Current>();
    }
}