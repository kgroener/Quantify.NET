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
        public string QuantityNamespace { get; set; }

        public string QuantityUnitName => $"{QuantityName}Unit";
        public string MetadataNamespace { get; set; }
        public string GenericTypeDefinition { get; set; }

        public string UnconstructedGenericTypeDefinition
        {
            get
            {
                const string GENERIC_TYPE_PART = "<(?<GenericType>[a-zA-Z0-9 ]+,?)+>";
                var genericTypesMatch = Regex.Match(GenericTypeDefinition, GENERIC_TYPE_PART);
                if (genericTypesMatch.Success)
                {
                    var captures = genericTypesMatch.Groups["GenericType"].Captures.Count;
                    var unconstructedGenericPart = $"<{new string(',', captures - 1)}>";
                    return Regex.Replace(GenericTypeDefinition, GENERIC_TYPE_PART, unconstructedGenericPart);
                }

                return GenericTypeDefinition;
            }
        }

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
            QuantityNamespace = data.QuantityNamespace;
        }

        public string[] UnitProperties { get; set; }
        public string[] PrefixableUnitProperties { get; set; }
    }

    internal class QuantityUnitPartConstructionData : QuantityConstructionData
    {
        public QuantityUnitPartConstructionData(QuantityConstructionData data)
        {
            MetadataSymbol = data.MetadataSymbol;
            QuantityName = data.QuantityName;
            MetadataNamespace = data.MetadataNamespace;
            GenericTypeDefinition = data.GenericTypeDefinition;
            GenericTypeConstraints = data.GenericTypeConstraints;
            QuantityDependencies = data.QuantityDependencies;
            QuantityNamespace = data.QuantityNamespace;
        }

        public string UnitPartName { get; set; }
        public string ResultingUnitPart { get; set; }

        public string[] UnitPartProperties { get; set; }
    }
}