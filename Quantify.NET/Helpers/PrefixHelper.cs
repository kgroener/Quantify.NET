//using System;
//using System.Collections.Generic;
//using System.Text.RegularExpressions;
//using Quantify.NET.Contracts;
//using Quantify.NET.Quantities.Metadata.Models;

//namespace Quantify.NET.Helpers
//{
//    internal static class PrefixHelper
//    {
//        private static readonly Regex PowerRegex = new Regex(@"\^(-?\d+)");

//        private static readonly IReadOnlyDictionary<string, PrefixData> Prefixes = new Dictionary<string, PrefixData>
//        {
//            {"Y", new PrefixData("Y", "yotta", 1E+24)},
//            {"Z", new PrefixData("Z", "zetta", 1E+21)},
//            {"E", new PrefixData("E", "exa", 1E+18)},
//            {"P", new PrefixData("P", "peta", 1E+15)},
//            {"T", new PrefixData("T", "tera", 1E+12)},
//            {"G", new PrefixData("G", "giga", 1E+9)},
//            {"M", new PrefixData("M", "mega", 1E+6)},
//            {"k", new PrefixData("k", "kilo", 1E+3)},
//            {"h", new PrefixData("h", "hecto", 1E+2)},
//            {"da", new PrefixData("da", "deca", 1E+1)},
//            {"d", new PrefixData("d", "deci", 1E-1)},
//            {"c", new PrefixData("c", "centi", 1E-2)},
//            {"m", new PrefixData("m", "milli", 1E-3)},
//            {"µ", new PrefixData("µ", "micro", 1E-6)},
//            {"n", new PrefixData("n", "nano", 1E-9)},
//            {"p", new PrefixData("p", "pico", 1E-12)},
//            {"f", new PrefixData("f", "femto", 1E-15)},
//            {"a", new PrefixData("a", "atto", 1E-18)},
//            {"z", new PrefixData("z", "zepto", 1E-21)},
//            {"y", new PrefixData("y", "yocto", 1E-24)}
//        };

//        public static bool TryGetPrefix(string unit, IQuantityMetadata metadata, out PrefixData prefix, out string baseUnit)
//        {
//            if (metadata.Units.ContainsKey(unit))
//            {
//                prefix = new PrefixData(string.Empty, string.Empty, 1);
//                baseUnit = unit;
//                return true;
//            }

//            const int MAXIMUM_PREFIX_CHARACTER_LENGTH = 2;
//            for (var i = 1; i <= MAXIMUM_PREFIX_CHARACTER_LENGTH; i++)
//            {
//                if (unit.Length <= i)
//                {
//                    prefix = null;
//                    baseUnit = unit;
//                    return false;
//                }

//                var firstCharacters = unit.Substring(0, i);

//                if (!Prefixes.TryGetValue(firstCharacters, out prefix))
//                {
//                    continue;
//                }

//                var remainderUnit = unit.Substring(i);
//                if (metadata.Units.TryGetValue(remainderUnit, out var unitDefinition)
//                    && !unitDefinition.Value.Flags.HasFlag(UnitMetadataFlags.NoPrefixAllowed))
//                {
//                    var match = PowerRegex.Match(remainderUnit);
//                    if (match.Success)
//                    {
//                        var power = int.Parse(match.Groups[1].Value);
//                        prefix = new PrefixData(prefix.Symbol, prefix.Name, Math.Pow(prefix.Factor, power));
//                    }

//                    baseUnit = remainderUnit;
//                    return true;
//                }
//            }

//            prefix = null;
//            baseUnit = unit;
//            return false;
//        }
//    }

//    internal class PrefixData
//    {
//        public PrefixData(string symbol, string name, double factor)
//        {
//            Symbol = symbol;
//            Name = name;
//            Factor = factor;
//        }

//        public double Factor { get; }
//        public string Name { get; }
//        public string Symbol { get; }
//    }
//}