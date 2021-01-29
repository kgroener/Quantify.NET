using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct Time : IValueWithUnit<TimeMetadata>
    {
        public Time(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Time u) => u.Value;

        public static double operator ^(Time u, double p) => Math.Pow(u.Value, p);
    }

    internal class TimeMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Time>();
    }
}