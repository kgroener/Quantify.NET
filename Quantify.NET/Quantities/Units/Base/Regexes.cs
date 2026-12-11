using System.Text.RegularExpressions;

namespace Quantify.NET.Quantities.Units.Base
{
    internal partial class Regexes
    {
        [GeneratedRegex(@"(?<OPERATOR>[·\.\/])?(?<UNIT>[\w°′″'""Δ₀-₉]+)(?<POWER>(?:(?:\^-?\d+)|(?:⁻?[⁰¹²³⁴⁵⁶⁷⁸⁹]+)))?")]
        public static partial Regex UnitCompositionRegex { get; }

        [GeneratedRegex(@"\G(?<OPERATOR>[·\.\/])?(?<UNIT>[^·\.\/\d\-\^⁻⁰¹²³⁴⁵⁶⁷⁸⁹]+)(?<POWER>\^?-?\d+|⁻?[⁰¹²³⁴⁵⁶⁷⁸⁹]+)?")]
        public static partial Regex AsciiUnitTokenRegex { get; }

        [GeneratedRegex(@"(\{[vV](?::(?<VALUE_FORMAT>[^}]+))?\})")]
        public static partial Regex ValueRegex { get; }
        [GeneratedRegex(@"(\{[uU](?::(?<UNIT_FORMAT>[^}]+))?\})")]
        public static partial Regex UnitRegex { get; }
    }
}
