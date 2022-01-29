using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Quantify.NET.Attributes;
using Quantify.NET.Extensions;
using Quantify.NET.Quantities.Metadata.Base;
using Quantify.NET.Quantities;
using Quantify.NET.Quantities.Units;

namespace Quantify.NET.Quantities.Metadata
{
    [UnitDefinition("W", "watt")]
    [UnitDefinition("hp", "horsepower", Factor = 745.699872)]
    [UnitDefinition("dBm", "decibel-milliwatts", PreOffset = -30, Factor = 0.1, LogarithmicScale = 10)]
    [UnitDefinitionFromComposition(typeof(Energy), 1, typeof(Time), -1)]
    [UnitDefinitionFromComposition(typeof(Force), 1, typeof(Velocity), 1)]
    internal class PowerMetadata : QuantityMetadataBase<Power, PowerUnit, PowerMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Energy() / c.Time(),
            (c) => c.Force() * c.Velocity(),
            //(c) => c.ElectricPotential * c.ElectricCurrent,
            //(c) => c.Torque * c.AngularVelocity,
            (c) => c.Mass() * (c.Length()^2) * (c.Time()^-3)
        };

        public override PowerUnit SI => PowerUnit.Watt;

        public override Power CreateQuantity(double value, string unit)
        {
            return new Power(value, (PowerUnit)unit);
        }
    }
}