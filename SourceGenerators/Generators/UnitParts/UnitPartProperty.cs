using System;
using System.Collections.Generic;
using System.Text;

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
        public string Value { get; }

        public override string ToString()
        {
            return AsInstanceProperty();
        }

        public string AsStaticProperty()
        {
            return $"public static {PropertyType} {Name} => new {PropertyType}(\"{Value}{(AddDot ? "." : "")}\");";
        }

        public string AsInstanceProperty()
        {
            return $"public {PropertyType} {Name} => new {PropertyType}($\"{{_prefix}}{Value}{(AddDot ? "." : "")}\");";
        }
    }
}
