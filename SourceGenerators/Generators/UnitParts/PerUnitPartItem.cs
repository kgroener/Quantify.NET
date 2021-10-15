using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class PerUnitPartItem : UnitPartsItemBase
    {
        private readonly string _nextType;

        public PerUnitPartItem(string unitPartType, string nextType = null) : base($"Per{unitPartType}")
        {
            _nextType = nextType ?? $"{unitPartType}UnitPart";

            Properties = new[] { new UnitPartProperty("Per", _nextType, string.Empty, false) };
        }

        public override string GenerateAsContainedCode()
        {
            return string.Join(Environment.NewLine, Properties.Select(p => p.AsStaticProperty()));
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
                _name = $""{{name}} "";
            }}

            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
        }
    }
}
