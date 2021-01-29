using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct Mass : IValueWithUnit<MassMetadata>
    {
        public Mass(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Mass u) => u.Value;

        public static double operator ^(Mass u, double p) => Math.Pow(u.Value, p);
    }

    internal class MassMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Mass>();
    }
}