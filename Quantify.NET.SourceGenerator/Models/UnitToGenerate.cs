using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.SourceGenerator.Models
{
    internal class UnitToGenerate
    {
        public string? Name { get; internal set; }
        public string? Namespace { get; internal set; }

        public string[] NonPrefixableUnits { get; internal set; }
        public string[] PrefixableUnits { get; internal set; }
        public string[] AliasUnits { get; internal set; }
    }
}
