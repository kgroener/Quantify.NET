using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class UnitPartItem : UnitPartsItemBase
    {
        public UnitPartItem(string typeName, string prefixType, UnitPartProperty[] properties) : base(typeName)
        {
            Properties = properties.Concat(GetPrefixProperties(prefixType)).ToArray();
            PrefixType = prefixType;
        }

        public UnitPartItem(string typeName, UnitPartProperty[] properties) : this(typeName, $"Prefix{typeName}UnitPart", properties)
        { }

        public string PrefixType { get; }

        public override string GenerateAsContainedCode()
        {
            return $@"{string.Join($"{Environment.NewLine}\t\t", Properties.Select(p => p.AsStaticProperty()))}";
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
                _prefix = string.IsNullOrEmpty(prefix) ? string.Empty : $""{{prefix}}"";
                _name = $""{{name}} "";
            }}                


            {string.Join($"{Environment.NewLine}\t\t\t", Properties.Select(p => p.AsInstanceProperty()))}
        }}
";
        }

        private static IEnumerable<UnitPartProperty> GetPrefixProperties(string prefixType)
        {
            yield return new UnitPartProperty("Yotta", prefixType, "Y", false);
            yield return new UnitPartProperty("Zetta", prefixType, "Z", false);
            yield return new UnitPartProperty("Exa", prefixType, "E", false);
            yield return new UnitPartProperty("Peta", prefixType, "P", false);
            yield return new UnitPartProperty("Tera", prefixType, "T", false);
            yield return new UnitPartProperty("Giga", prefixType, "G", false);
            yield return new UnitPartProperty("Mega", prefixType, "M", false);
            yield return new UnitPartProperty("Kilo", prefixType, "k", false);
            yield return new UnitPartProperty("Hecto", prefixType, "h", false);
            yield return new UnitPartProperty("Deca", prefixType, "da", false);
            yield return new UnitPartProperty("Deci", prefixType, "d", false);
            yield return new UnitPartProperty("Centi", prefixType, "c", false);
            yield return new UnitPartProperty("Milli", prefixType, "m", false);
            yield return new UnitPartProperty("Micro", prefixType, "µ", false);
            yield return new UnitPartProperty("Nano", prefixType, "n", false);
            yield return new UnitPartProperty("Pico", prefixType, "p", false);
            yield return new UnitPartProperty("Femto", prefixType, "f", false);
            yield return new UnitPartProperty("Atto", prefixType, "a", false);
            yield return new UnitPartProperty("Zepto", prefixType, "z", false);
            yield return new UnitPartProperty("Yocto", prefixType, "y", false);
        }
    }
}
