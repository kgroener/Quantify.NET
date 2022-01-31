using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.Models
{
    internal class UnitProperty
    {
        public string PropertyName { get; set; }
        public string PropertyValue { get; set; }
        public bool RequiresReformatOfUnit { get; set; }
        public bool PrefixAllowed { get; internal set; }
    }
}
