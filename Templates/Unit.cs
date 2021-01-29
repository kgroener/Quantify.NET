using Apocalibs.Units.Contracts;
using System;
using System.Linq.Expressions;

namespace Apocalibs.Units.Types
{
    public readonly struct $UnitName$ : IValueWithUnit<$UnitName$Metadata>
    {
        public $UnitName$(double value, string unit)
        {
            Value = value;
            Unit = unit;
        }

        public string Unit { get; }

        public double Value { get; }

        public static implicit operator double($UnitName$ u) => u.Value;

        public static double operator ^($UnitName$ u, double p) => Math.Pow(u.Value, p);
    }

    internal class $UnitName$Metadata : IUnitMetadata
    {
        public Expression<Func<IUnitContainer, double>> CompoundExpression => (c) => throw new NotImplementedException();
    }
}