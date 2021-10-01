using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class MergedUnitPartsItem : UnitPartsItemBase
    {
        public MergedUnitPartsItem(params UnitPartsItemBase[] startingParts) : base(GetMergedName(startingParts))
        {
            Properties = startingParts.SelectMany(p => p.Properties).ToArray();
        }

        public MergedUnitPartsItem(string mergedName, params UnitPartProperty[] properties) : base(mergedName)
        {
            Properties = properties;
        }

        public override string GenerateAsStandaloneSourceCode()
        {
            return $@"
        public readonly struct {UnitPartTypeName}
        {{
            private readonly string _prefix;

            internal {UnitPartTypeName}(string prefix)
            {{
                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : $""{{prefix}}"";
            }}

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
        }

        public override string GenerateAsContainedCode()
        {
            return string.Join($"{Environment.NewLine}\t\t", Properties
                .Select(p => p.AsStaticProperty()));
        }

        private static string GetMergedName(UnitPartsItemBase[] parts)
        {
            return $"Merged{string.Join("And", parts.Select(p => p.UnitPartTypeName.Replace("UnitPart", "")))}";
        }
    }
}
