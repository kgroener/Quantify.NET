using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct Luminousity : IValueWithUnit<LuminousityMetadata>
    {
        public Luminousity(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Luminousity u) => u.Value;

        public static double operator ^(Luminousity u, double p) => Math.Pow(u.Value, p);
    }

    internal class LuminousityMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Luminousity>();
    }
}