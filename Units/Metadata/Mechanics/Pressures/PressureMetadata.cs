using Apocalibs.Units.Attributes;
using Apocalibs.Units.Metadata.Models;
using Apocalibs.Units.Quantities;
using Apocalibs.Units.Quantities.Offsets.Contract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

//using Apocalibs.Units.Models;

[assembly: UnitDefinition(typeof(Pressure), "\"H2O", "inH2O")]
[assembly: UnitDefinition(typeof(Pressure), "inAq", "inH2O")]
[assembly: UnitDefinition(typeof(Pressure), "\"Hg", "inHg")]

namespace Apocalibs.Units.Metadata.Mechanics.Pressures
{
    internal class PressureMetadata<TOffset> : QuantityMetadataBase<Pressure<TOffset>, PressureMetadata<TOffset>> where TOffset : IPressureOffset, new()
    {
        private readonly TOffset _offset;

        public PressureMetadata()
        {
            _offset = new TOffset();
        }

        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force / c.Area,
            (c) => c.Mass / (c.Length * (c.Time^2)),
        };

        public override SIDimensions Dimensions => Pressure.Metadata.Dimensions;

        public override string SI => $"{Pressure.Metadata.SI} {_offset.Postfix}";

        private double ConvertFromSI(double si, string unit, UnitDefinition unitDefinition)
        {
            var siWithoutOffset = si + _offset.Value.AsSI().Value;
            var valueWithoutOffset = unitDefinition.ConvertFromSI(siWithoutOffset);
            return valueWithoutOffset - _offset.Value.AsUnit(unit).Value;
        }

        private double ConvertToSI(double v, string unit, UnitDefinition unitDefinition)
        {
            var valueWithoutOffset = v + _offset.Value.AsUnit(unit).Value;
            var siWithoutOffset = unitDefinition.ConvertToSI(valueWithoutOffset);
            return siWithoutOffset - _offset.Value.AsSI().Value;
        }

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            return Pressure.Metadata.Units.ToDictionary(
                u => $"{u.Key} {_offset.Postfix}",
                u => new Lazy<UnitDefinition>(() => new UnitDefinition($"{u.Value.Value.FullName} ({_offset.FullName})",
                    v => ConvertToSI(v, u.Key, u.Value.Value),
                    si => ConvertFromSI(si, u.Key, u.Value.Value),
                    u.Value.Value.Flags)));
        }
    }

    internal class PressureMetadata : QuantityMetadataBase<Pressure, PressureMetadata>
    {
        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
        {
            (c) => c.Force / c.Area,
            (c) => c.Mass / (c.Length * (c.Time^2)),
        };

        public override SIDimensions Dimensions => new SIDimensions { Mass = 1, Length = -1, Time = 2 };

        public override string SI => "Pa";

        private double ConvertFromSI(double si, UnitDefinition force, UnitDefinition area)
        {
            var forcePart = force.ConvertFromSI(si);
            var areaPart = area.ConvertFromSI(1);

            return forcePart / areaPart;
        }

        private double ConvertToSI(double v, UnitDefinition force, UnitDefinition area)
        {
            var forcePart = force.ConvertToSI(v);
            var areaPart = area.ConvertToSI(1);

            return forcePart / areaPart;
        }

        private Lazy<UnitDefinition> CreatePressureUnitMetadataFromForceAndArea(UnitDefinition force, UnitDefinition area)
        {
            return new Lazy<UnitDefinition>(() => new UnitDefinition($"{force.FullName} per {area.FullName}",
                v => ConvertToSI(v, force, area),
                si => ConvertFromSI(si, force, area),
                UnitMetadataFlags.IsComposedOfMultipleBaseUnits | force.Flags | area.Flags));
        }

        protected override Dictionary<string, Lazy<UnitDefinition>> ConfigureUnits()
        {
            var units = Force.Metadata.Units.Zip(Area.Metadata.Units, (f, a) => new { Force = f, Area = a })
                .ToDictionary(
                    v => $"{v.Force.Key}/{v.Area.Key}",
                    v => CreatePressureUnitMetadataFromForceAndArea(v.Force.Value.Value, v.Area.Value.Value));

            //var massPerAccelerationUnits = Mass.Metadata.Units.Zip(Acceleration.Metadata.Units, (m, a) => new { Mass = m, Acceleration = a })
            //    .ToDictionary(
            //        v => $"{v.Mass.Key}/{v.Acceleration.Key}",
            //        v => CreatePressureUnitMetadataFromMassAndAcceleration(v.Mass.Value, v.Acceleration.Value));

            units.Add("Pa", new Lazy<UnitDefinition>(() => new UnitDefinition("pascal", v => v, si => si, UnitMetadataFlags.SI)));
            units.Add("bar", new Lazy<UnitDefinition>(() => new UnitDefinition("bar", v => v / 1E-5, si => si * 1E-5)));
            units.Add("psi",
                new Lazy<UnitDefinition>(() => new UnitDefinition("pound per square inch", v => v * 6894.7572932, si => si / 6894.7572932, UnitMetadataFlags.Imperial)));
            units.Add("atm", new Lazy<UnitDefinition>(() => new UnitDefinition("atmosphere", v => v * 101325.0, si => si / 101325.0, UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("Torr",
                new Lazy<UnitDefinition>(() => new UnitDefinition("torr", v => v * (101325.0 / 760.0), si => si / (101325.0 / 760.0), UnitMetadataFlags.NoPrefixAllowed)));
            units.Add("mH2O", new Lazy<UnitDefinition>(() => new UnitDefinition("meter water", v => v * 9806.38, si => si / 9806.38)));
            units.Add("inH2O", new Lazy<UnitDefinition>(() => new UnitDefinition("inch water", v => v * 249.08890833333, si => si / 249.08890833333, UnitMetadataFlags.Imperial)));
            units.Add("ftH2O", new Lazy<UnitDefinition>(() => new UnitDefinition("foot water", v => v * 2989.0669, si => si / 2989.0669, UnitMetadataFlags.Imperial)));
            units.Add("mHg", new Lazy<UnitDefinition>(() => new UnitDefinition("meter mercury", v => v * 133322, si => si / 133322)));
            units.Add("inHg", new Lazy<UnitDefinition>(() => new UnitDefinition("inch mercury", v => v * 3386.3886666667, si => si / 3386.3886666667, UnitMetadataFlags.Imperial)));

            return units;
        }
    }
}