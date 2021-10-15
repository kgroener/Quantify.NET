using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class PrefixUnitPartItem : UnitPartsItemBase
    {
        public PrefixUnitPartItem(string typeName, UnitPartProperty[] properties) : base($"Prefix{typeName}")
        {
            Properties = properties;
        }

        public override string GenerateAsContainedCode()
        {
            return "\t\t" + string.Join($"{Environment.NewLine}\t\t", Properties.Select(p => p.AsStaticProperty()));
        }

        public override string GenerateAsStandaloneSourceCode()
        {
            return $@"
        public readonly struct {UnitPartTypeName}
        {{
            private readonly string _prefix;
            private readonly string _name;

            internal {UnitPartTypeName}(string prefix, string name)
            {{
                _prefix = prefix;
                _name = name;
            }}

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
        }
    }
}
