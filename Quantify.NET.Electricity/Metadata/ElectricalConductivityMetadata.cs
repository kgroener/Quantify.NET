//using System;
//using System.Collections.Generic;
//using System.Linq.Expressions;
//using Quantify.NET.Attributes;
//using Quantify.NET.Quantities;
//using Quantify.NET.Quantities.Metadata.Base;

//namespace Quantify.NET.Electricity.Metadata
//{
//    [UnitDefinitionFromComposition(typeof(ElectricalConductance), 1, typeof(Length), -1)]
//    internal class ElectricalConductivityMetadata : QuantityMetadataBase<ElectricalConductivity, ElectricalConductivityUnit, ElectricalConductivityMetadata>
//    {
//        public override IEnumerable<Expression<Func<QuantityContainer, double>>> Compositions => new Expression<Func<QuantityContainer, double>>[]
//        {
//            c => c.ElectricalConductance / c.Length
//        };

//        public override ElectricalConductivityUnit SI => ElectricalConductivityUnit.SiemensPerMeter;

//        public override ElectricalConductivity CreateQuantity(double value, string unit)
//        {
//            return new ElectricalConductivity(value, (ElectricalConductivityUnit)unit);
//        }
//    }
//}