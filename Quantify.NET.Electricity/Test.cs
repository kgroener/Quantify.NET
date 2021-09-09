//using Quantify.NET.Electricity;
//using Quantify.NET.Quantities.Metadata.Models;
//using Quantify.NET.Quantities.Units;
//using Quantify.NET.Helpers;
//using System;

//namespace Quantify.NET.Electricity.Units2
//{
//    public readonly struct ElectricChargeUnit
//    {
//        internal ElectricChargeUnit(string abbreviation)
//        {
//            Abbreviation = abbreviation;
//        }

//        public string Abbreviation { get; }

//        private static ElectricChargeUnit FromUnit(string abbreviation)
//        {
//            return new ElectricChargeUnit(abbreviation);
//        }

//        public static bool TryParse(string abbreviation, out ElectricChargeUnit unitDefinition)
//        {
//            if (QuantityConversionHelper.TryGetUnitDefinition(abbreviation, ElectricCharge.Metadata, out _))
//            {
//                unitDefinition = FromUnit(abbreviation);
//                return true;
//            }

//            unitDefinition = default;
//            return false;
//        }

//        public static ElectricChargeUnit Parse(string abbreviation)
//        {
//            if (!TryParse(abbreviation, out var unitDefinition))
//            {
//                throw new ArgumentException($"{abbreviation} is not recognized as a valid unit for ElectricCharge");
//            }

//            return unitDefinition;
//        }

//        public static explicit operator ElectricChargeUnit(string abbreviation)
//        {
//            return Parse(abbreviation);
//        }

//        public static implicit operator string(ElectricChargeUnit unit)
//        {
//            return unit.Abbreviation;
//        }

//        public override string ToString()
//        {
//            return Abbreviation;
//        }

//        public static TimeUnitPart "ampere" => new TimeUnitPart("A");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Yotta => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("Y");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Zetta => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("Z");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Exa => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("E");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Peta => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("P");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Tera => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("T");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Giga => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("G");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Mega => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("M");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Kilo => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("k");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Hecto => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("h");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Deca => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("da");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Deci => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("d");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Centi => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("c");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Milli => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("m");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Micro => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("µ");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Nano => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("n");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Pico => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("p");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Femto => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("f");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Atto => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("a");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Zepto => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("z");
//        public static MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart Yocto => new MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart("y");
//        public static ElectricChargeUnit Coulomb => new ElectricChargeUnit("C");
//        public static ElectricChargeUnit Faraday => new ElectricChargeUnit("faraday");
//        public static ElectricChargeUnit ElementaryCharge => new ElectricChargeUnit("e");


//        public readonly struct TimeUnitPart
//        {
//            private readonly string _prefix;

//            internal TimeUnitPart(string prefix)
//            {
//                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : "{prefix}.";
//            }

//            public ElectricChargeUnit "second" => new ElectricChargeUnit("{_prefix}s");
//            public ElectricChargeUnit "minute" => new ElectricChargeUnit("{_prefix}m");
//            public ElectricChargeUnit "hour" => new ElectricChargeUnit("{_prefix}h");
//            public ElectricChargeUnit "day" => new ElectricChargeUnit("{_prefix}d");
//            public ElectricChargeUnit "week" => new ElectricChargeUnit("{_prefix}wk");
//            public ElectricChargeUnit "month" => new ElectricChargeUnit("{_prefix}mo");
//            public ElectricChargeUnit "year" => new ElectricChargeUnit("{_prefix}yr");
//            public ElectricChargeUnit "fortnight" => new ElectricChargeUnit("{_prefix}fn");
//            public ElectricChargeUnit "century" => new ElectricChargeUnit("{_prefix}century");
//            public PrefixTimeUnitPart Yotta => new PrefixTimeUnitPart("{_prefix}Y");
//            public PrefixTimeUnitPart Zetta => new PrefixTimeUnitPart("{_prefix}Z");
//            public PrefixTimeUnitPart Exa => new PrefixTimeUnitPart("{_prefix}E");
//            public PrefixTimeUnitPart Peta => new PrefixTimeUnitPart("{_prefix}P");
//            public PrefixTimeUnitPart Tera => new PrefixTimeUnitPart("{_prefix}T");
//            public PrefixTimeUnitPart Giga => new PrefixTimeUnitPart("{_prefix}G");
//            public PrefixTimeUnitPart Mega => new PrefixTimeUnitPart("{_prefix}M");
//            public PrefixTimeUnitPart Kilo => new PrefixTimeUnitPart("{_prefix}k");
//            public PrefixTimeUnitPart Hecto => new PrefixTimeUnitPart("{_prefix}h");
//            public PrefixTimeUnitPart Deca => new PrefixTimeUnitPart("{_prefix}da");
//            public PrefixTimeUnitPart Deci => new PrefixTimeUnitPart("{_prefix}d");
//            public PrefixTimeUnitPart Centi => new PrefixTimeUnitPart("{_prefix}c");
//            public PrefixTimeUnitPart Milli => new PrefixTimeUnitPart("{_prefix}m");
//            public PrefixTimeUnitPart Micro => new PrefixTimeUnitPart("{_prefix}µ");
//            public PrefixTimeUnitPart Nano => new PrefixTimeUnitPart("{_prefix}n");
//            public PrefixTimeUnitPart Pico => new PrefixTimeUnitPart("{_prefix}p");
//            public PrefixTimeUnitPart Femto => new PrefixTimeUnitPart("{_prefix}f");
//            public PrefixTimeUnitPart Atto => new PrefixTimeUnitPart("{_prefix}a");
//            public PrefixTimeUnitPart Zepto => new PrefixTimeUnitPart("{_prefix}z");
//            public PrefixTimeUnitPart Yocto => new PrefixTimeUnitPart("{_prefix}y");
//        }


//        public readonly struct PrefixTimeUnitPart
//        {
//            private readonly string _prefix;

//            internal PrefixTimeUnitPart(string prefix)
//            {
//                _prefix = prefix;
//            }

//            public ElectricChargeUnit "second" => new ElectricChargeUnit("{_prefix}s");
//        }


//        public readonly struct MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart
//        {
//            private readonly string _prefix;

//            internal MergedPrefixElectricCurrentAndPrefixElectricChargeUnitPart(string prefix)
//            {
//                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : "{prefix}.";
//            }

//            public TimeUnitPart "ampere" => new TimeUnitPart("{_prefix}A");
//        }

//    }

//}