using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using static Quantify.NET.SourceGenerators.Generators.UnitPartsGenerator;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class UnitPartProperty
    {
        public UnitPartProperty(string name, UnitPart type, string value, bool addDot = true, bool isPrefix = false)
        {
            Name = name;
            PropertyType = type;
            Value = value;
            AddDot = !type.IsFinalUnitType && addDot;
            IsPrefix = isPrefix;
        }

        public UnitPart PropertyType { get; set; }
        public string Name { get; }
        public bool AddDot { get; }
        public bool IsPrefix { get; }

        public string ReadableName
        {
            get
            {
                var splittedName = Regex.Split(Name, @"(?<=\p{Lu})(?=\p{Lu}\p{Ll})|(?<=\P{Lu})(?=\p{Lu})|(?<=\p{L})(?=\P{L})");
                return string.Join(" ", splittedName.Select(n => n.ToLowerInvariant()));
            }
        }

        public string Value { get; }

        public override string ToString()
        {
            return AsInstanceProperty();
        }

        private static string EscapeString(string str)
        {
            return str.Replace("\"", "\\\"");
        }

        public string AsStaticProperty()
        {
            return $"public static {PropertyType.Name} {Name} => new {PropertyType.Name}(\"{EscapeString(Value)}{(AddDot ? "." : "")}\", \"{ReadableName}{(IsPrefix ? "" : " ")}\");";
        }

        public string AsInstanceProperty()
        {
            return $"public {PropertyType.Name} {Name} => new {PropertyType.Name}($\"{{_prefix}}{EscapeString(Value)}{(AddDot ? "." : "")}\", $\"{{_name}}{ReadableName}{(IsPrefix ? "" : " ")}\");";
        }
    }
}
