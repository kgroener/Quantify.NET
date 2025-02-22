using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quantify.NET.Attributes
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    internal class UnitAliasAttribute : Attribute
    {
        public UnitAliasAttribute(string abbreviation, string name = null)
        {
            Abbreviation = abbreviation;
            Name = name;
        }

        public string Abbreviation { get; }
        public string Name { get; }
    }
}
