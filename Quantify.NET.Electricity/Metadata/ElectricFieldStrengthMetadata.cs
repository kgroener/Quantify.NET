//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using Quantify.NET.Attributes;
//using Quantify.NET.Quantities;
//using Quantify.NET.Quantities.Metadata.Base;

//namespace Quantify.NET.Electricity.Metadata
//{
//    [UnitDefinitionFromComposition(typeof(ElectricPotential), 1, typeof(Length), -1)]
//    internal class ElectricalFieldStrengthMetadata : QuantityMetadataBase<ElectricalFieldStrength, ElectricalFieldStrengthUnit, ElectricalFieldStrengthMetadata>
//    {
//        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
//        {
//            c =>  c.ElectricPotential / c.Length
//        };

//        public override ElectricalFieldStrengthUnit SI => ElectricalFieldStrengthUnit.VoltPerMeter;

//        public override ElectricalFieldStrength CreateQuantity(double value, string unit)
//        {
//            return new ElectricalFieldStrength(value, (ElectricalFieldStrengthUnit)unit);
//        }
//    }
//}