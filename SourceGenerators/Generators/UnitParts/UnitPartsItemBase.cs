using System;
using System.Collections.Generic;
using System.Text;

namespace Quantify.NET.SourceGenerators.Generators.UnitParts
{
    internal abstract class UnitPartsItemBase
    {
        public UnitPartsItemBase(string name)
        {
            UnitPartTypeName = $"{name}UnitPart";
        }

        public string UnitPartTypeName { get; }
        public UnitPartProperty[] Properties { get; protected set; }

        public abstract string GenerateAsStandaloneSourceCode();

        public abstract string GenerateAsContainedCode();

        public override string ToString()
        {
            return UnitPartTypeName;
        }
    }
}
