using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct Temperature : IValueWithUnit<TemperatureMetadata>
    {
        public Temperature(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double(Temperature u) => u.Value;

        public static double operator ^(Temperature u, double p) => Math.Pow(u.Value, p);
    }

    internal class TemperatureMetadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => c.UnitOf<Temperature>();
    }
}