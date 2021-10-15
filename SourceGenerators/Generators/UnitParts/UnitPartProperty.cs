using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal class UnitPartProperty
    {
        public bool AddDot { get; }

        public UnitPartProperty(string name, string type, string value, bool addDot = true)
        {
            Name = name;
            PropertyType = type;
            Value = value;
            AddDot = type.EndsWith("UnitPart") && addDot;
        }

        public string PropertyType { get; set; }
        public string Name { get; }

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
            return $"public static {PropertyType} {Name} => new {PropertyType}(\"{EscapeString(Value)}{(AddDot ? "." : "")}\", \"{ReadableName}\");";
        }

        public string AsInstanceProperty()
        {
            return $"public {PropertyType} {Name} => new {PropertyType}($\"{{_prefix}}{EscapeString(Value)}{(AddDot ? "." : "")}\", $\"{{_name}}{ReadableName}\");";
        }
    }
}
