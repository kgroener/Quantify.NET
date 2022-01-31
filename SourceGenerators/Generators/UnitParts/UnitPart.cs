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
            UID = _isFinalUnitType ? Name : string.Join(";", _properties.Select(p => $"{p.Name}{(p.AddDot ? "." : "")}{p.Value}"));
        }

        public UnitPart(string name, params UnitPartProperty[] properties)
        {
            _name = name;
            _properties = properties?.ToList() ?? new List<UnitPartProperty>();
            UID = _isFinalUnitType ? Name : string.Join(";", _properties.Select(p => $"{p.Name}{(p.AddDot ? "." : "")}{p.Value}"));
        }

        public List<UnitPartProperty> Properties => _properties;
        public string Name => _name;
        public bool IsFinalUnitType => _isFinalUnitType;

        public string UID { get; }

        public string GenerateCode(int indentLevel = 0, bool asStatic = true, Dictionary<string, UnitPart> buildStructures = null)
        {
            buildStructures = buildStructures ?? new Dictionary<string, UnitPart>();

            var codeBuilder = new StringBuilder();

            foreach (var child in _properties
                .Where(p => p.PropertyType.Properties.Any() && !buildStructures.ContainsKey(p.PropertyType.UID))
                .Select(p => p.PropertyType)
                .Distinct())
            {
                codeBuilder
                    .Append(child.GenerateCode(2, false, buildStructures));
            }

            if (buildStructures.ContainsKey(UID))
            {
                return codeBuilder.ToString();
            }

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
                if (buildStructures.ContainsKey(property.PropertyType.UID))
                {
                    property.PropertyType = buildStructures[property.PropertyType.UID];
                }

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
                buildStructures.Add(UID, this);
            }
            else
            {
                codeBuilder.AppendLine();
            }

            return codeBuilder.ToString();
        }
    }
}
