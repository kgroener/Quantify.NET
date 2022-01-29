using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class UnitPart
    {
        private readonly string _name;
        private readonly bool _isFinalUnitType;
        private readonly List<UnitPartProperty> _properties;

        public UnitPart(string name, bool isFinalUnitType = false)
        {
            _name = name;
            _isFinalUnitType = isFinalUnitType;
            _properties = new List<UnitPartProperty>();
        }

        public UnitPart(string name, params UnitPartProperty[] properties)
        {
            _name = name;
            _properties = properties?.ToList() ?? new List<UnitPartProperty>();
        }
        public List<UnitPartProperty> Properties => _properties;
        public string Name => _name;
        public bool IsFinalUnitType => _isFinalUnitType;

        public string GenerateCode(int indentLevel = 0, bool asStatic = true, HashSet<string> buildStructures = null)
        {
            buildStructures = buildStructures ?? new HashSet<string>();

            var codeBuilder = new StringBuilder();

            if (!asStatic)
            {
                codeBuilder
                    .Append(new string('\t', indentLevel)).AppendLine($"public readonly struct {_name}")
                    .Append(new string('\t', indentLevel)).AppendLine("{")
                    .Append(new string('\t', indentLevel + 1)).AppendLine("private readonly string _prefix;")
                    .Append(new string('\t', indentLevel + 1)).AppendLine("private readonly string _name;")
                    .AppendLine()
                    .Append(new string('\t', indentLevel + 1)).AppendLine($"public {_name}(string prefix, string name)")
                    .Append(new string('\t', indentLevel + 1)).AppendLine("{")
                    .Append(new string('\t', indentLevel + 2)).AppendLine("_prefix = prefix;")
                    .Append(new string('\t', indentLevel + 2)).AppendLine("_name = name;")
                    .Append(new string('\t', indentLevel + 1)).AppendLine("}")
                    .AppendLine();
            }

            foreach (var property in _properties)
            {
                if (asStatic)
                {
                    codeBuilder.Append(new string('\t', indentLevel + 2)).AppendLine(property.AsStaticProperty());
                }
                else
                {
                    codeBuilder.Append(new string('\t', indentLevel + 1)).AppendLine(property.AsInstanceProperty());
                }
            }

            if (!asStatic)
            {
                codeBuilder.Append(new string('\t', indentLevel)).AppendLine("}").AppendLine();
                buildStructures.Add(_name);
            }
            else
            {
                codeBuilder.AppendLine();
            }

            foreach (var child in _properties
                .Where(p => p.PropertyType.Properties.Any() && !buildStructures.Contains(p.PropertyType.Name))
                .Select(p => p.PropertyType)
                .Distinct())
            {
                codeBuilder
                    .Append(child.GenerateCode(2, false, buildStructures));
            }

            return codeBuilder.ToString();
        }
    }
}
