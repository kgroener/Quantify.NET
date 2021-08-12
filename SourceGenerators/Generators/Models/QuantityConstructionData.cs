using Microsoft.CodeAnalysis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Quantify.NET.SourceGenerators.Generators.Models
{
    internal class QuantityConstructionData
    {
        public INamedTypeSymbol MetadataSymbol { get; set; }
        public string QuantityName { get; set; }
        public string QuantityNamespace => Regex.Replace(MetadataNamespace, @"(\.\w*?Metadatas?)", "", RegexOptions.IgnoreCase);
        public string QuantityUnitName => $"{QuantityName}Unit";
        public string MetadataNamespace { get; set; }
        public string GenericTypeDefinition { get; set; }
        public string[] GenericTypeConstraints { get; set; }

        public string[] QuantityDependencies { get; set; }
    }

    internal class QuantityUnitConstructionData : QuantityConstructionData
    {
        public QuantityUnitConstructionData(QuantityConstructionData data)
        {
            MetadataSymbol = data.MetadataSymbol;
            QuantityName = data.QuantityName;
            MetadataNamespace = data.MetadataNamespace;
            GenericTypeDefinition = data.GenericTypeDefinition;
            GenericTypeConstraints = data.GenericTypeConstraints;
            QuantityDependencies = data.QuantityDependencies;
        }

        public string[] UnitProperties { get; set; }
        public string[] PrefixableUnitProperties { get; set; }
    }
}