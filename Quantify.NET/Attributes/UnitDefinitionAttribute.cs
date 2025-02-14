//using System;
//using Quantify.NET.Quantities.Metadata.Models;

//namespace Quantify.NET.Attributes
//{
//    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
//    public class UnitDefinitionAttribute : Attribute
//    {
//        public UnitDefinitionAttribute(
//            string abbreviation,
//            string name) : this(abbreviation, name, null)
//        {
//            Abbreviation = abbreviation;
//            Name = name;
//        }

//        private UnitDefinitionAttribute(
//            string abbreviation,
//            string name,
//            string equivalentAbbreviation,
//            double factorToEquivalentUnit = 1,
//            double preFactorOffset = 0,
//            double postFactorOffset = 0,
//            double logarithmicScale = 0,
//            bool allowPrefixes = false)
//        {
//            Abbreviation = abbreviation;
//            Name = name;
//            UnitTo = equivalentAbbreviation;
//            Factor = factorToEquivalentUnit;
//            PreOffset = preFactorOffset;
//            PostOffset = postFactorOffset;
//            LogarithmicScale = logarithmicScale;
//            AllowPrefixes = allowPrefixes;
//        }

//        public string Abbreviation { get; }
//        public string Alias { get; set; }
//        public bool AllowPrefixes { get; set; }
//        public double Factor { get; set; }
//        public bool IsAlias => !string.IsNullOrEmpty(Alias);
//        public bool IsConversionToSI => string.IsNullOrEmpty(UnitTo) && !IsAlias;
//        public string Name { get; }
//        public double PostOffset { get; set; }
//        public double PreOffset { get; set; }
//        public string UnitTo { get; set; }
//        public UnitMetadataFlags Flags { get; set; }
//        public double LogarithmicScale { get; set; }
//    }
//}