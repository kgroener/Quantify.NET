using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using Quantify.NET.Attributes;
using Quantify.NET.Metadata.Base;
using Quantify.NET.Metadata.Models;
using Quantify.NET.Quantities;

namespace Quantify.NET.Metadata
{
    [UnitDefinition("W", "watt")]
    [UnitDefinition("hp", "horsepower", Factor = 745.699872)]
    [UnitDefinition("dBm", "decibel-milliwatts", PreOffset = -30, Factor = 0.1, LogarithmicScale = 10)]
    internal class PowerMetadata : QuantityMetadataBase<Power, PowerUnit, PowerMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Energy / c.Time,
            (c) => c.Force * c.Velocity,
            //(c) => c.Voltage * c.ElectricalCurrent,
            //(c) => c.Torque * c.AngularVelocity,
            (c) => c.Mass * (c.Length^2) *  (c.Time^-3)
        };

        public override PowerUnit SI => PowerUnit.Watt;
        public override Power CreateQuantity(double value, string unit)
        {
            return new Power(value, PowerUnit.FromUnit(unit));
        }
    }
}
