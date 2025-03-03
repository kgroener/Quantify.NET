using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Quantify.NET.Quantities.Units.Base
{
    internal partial class Regexes
    {
        [GeneratedRegex(@"(?<OPERATOR>[\.\/])?(?<UNIT>[\w°]+)(?<POWER>(?:(?:\^-?\d+?)|(?:⁻?[⁰¹²³⁴⁵⁶⁷⁸⁹]+)))?")]
        public static partial Regex UnitCompositionRegex { get; }

        [GeneratedRegex(@"[vV](\{(?<VALUE_FORMAT>.+)\})?")]
        public static partial Regex ValueRegex { get; }
        [GeneratedRegex(@"[uU](\{(?<UNIT_FORMAT>.+)\})?")]
        public static partial Regex UnitRegex { get; }
    }
}
