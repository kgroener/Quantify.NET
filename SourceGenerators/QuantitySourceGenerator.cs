using Quantify.NET.SourceGenerators.SyntaxReceivers;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Quantify.NET.SourceGenerators
{
    //[Generator]
    public class QuantitySourceGenerator : ISourceGenerator
    {
        private const string QuantitySourceCode = @"
using Quantify.NET.Contracts;
using Quantify.NET.Helpers;
using System;
using System.Linq;

namespace Quantify.NET.Quantities
{
    ##DEFINITION##
    {
        private readonly string _originalUnit;
        private readonly double _originalValue;
        private readonly ##UNIT_TYPE## _unit;

        private ##NAME##(double originalValue, ##UNIT_TYPE## originalUnit, double newValue, ##UNIT_TYPE## newUnit)
        {
            _originalValue = originalValue;
            _originalUnit = (string)originalUnit;
            Value = newValue;
            _unit = newUnit;
        }

        public ##NAME##(double value, ##UNIT_TYPE## unit) : this(value, unit, value, unit)
        {
        }

        internal static ##METADATA## Metadata => ##METADATA##.Instance;

        string IQuantity.Unit => (string)_unit;
        public ##UNIT_TYPE## Unit => _unit;

        public double Value { get; }

        public static implicit operator double(##TYPE## l)
        {
            return l.Value;
        }

        public static ##TYPE## operator -(##TYPE## a, ##TYPE## b)
        {
            return a.Subtract<##TYPE##, ##UNIT_TYPE##, ##METADATA##>(b, Metadata, (v, u) => new ##TYPE##(v, (##UNIT_TYPE##)u));
        }

        public static ##TYPE## operator +(##TYPE## a, ##TYPE## b)
        {
            return a.Add<##TYPE##, ##UNIT_TYPE##, ##METADATA##>(b, Metadata, (v, u) => new ##TYPE##(v, (##UNIT_TYPE##)u));
        }

        public static double operator ^(##TYPE## a, int b)
        {
            return Math.Pow(a.Value, b);
        }

        public ##TYPE## AsSI()
        {
            return AsUnit((##UNIT_TYPE##)Metadata.SI);
        }

        IQuantity IQuantity.AsSI()
        {
            return AsUnit((##UNIT_TYPE##)Metadata.SI);
        }

        public ##TYPE## AsUnit(##UNIT_TYPE## unit)
        {
            return this.AsUnit<##TYPE##, ##UNIT_TYPE##, ##METADATA##>((string)unit, _originalValue, _originalUnit, Metadata,
                (ov, ou, nv, nu) => new ##TYPE##(ov, (##UNIT_TYPE##)ou, nv, (##UNIT_TYPE##)nu));
        }

        IQuantity IQuantity.AsUnit(string unit)
        {
            return this.AsUnit<##TYPE##, ##UNIT_TYPE##, ##METADATA##>(unit, _originalValue, _originalUnit, Metadata,
                (ov, ou, nv, nu) => new ##TYPE##(ov, (##UNIT_TYPE##)ou, nv, (##UNIT_TYPE##)nu));
        }

        public int CompareTo(##TYPE## other)
        {
            if (Unit == other.Unit)
            {
                return Value.CompareTo(other.Value);
            }

            return Value.CompareTo(other.AsUnit(Unit));
        }

        public int CompareTo(object obj)
        {
            if (!(obj is ##TYPE## other))
            {
                return 1;
            }

            return CompareTo(other);
        }

        public bool Equals(##TYPE## other)
        {
            if (Unit == other.Unit)
            {
                return Value.Equals(other.Value);
            }

            return Value.AreAlmostEqual(other.AsUnit(Unit));
        }

        public override string ToString()
        {
            return ToString(null, null);
        }

        public string ToString(string format)
        {
            return ToString(format, null);
        }

        public string ToString(IFormatProvider formatProvider)
        {
            return ToString(null, formatProvider);
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            return this.ToString(Metadata, format, formatProvider);
        }
    }
}
";

        private static readonly IReadOnlyDictionary<string, (string Name, int Rank)> Prefixes = new Dictionary<string, (string Name, int Rank)>
        {
            {"Y", ("Yotta", 10)},
            {"Z", ("Zetta", 9)},
            {"E", ("Exa"  , 8)} ,
            {"P", ("Peta" , 7)},
            {"T", ("Tera" , 6)},
            {"G", ("Giga" , 5)},
            {"M", ("Mega" , 4)},
            {"k", ("Kilo" , 1)},
            {"h", ("Hecto", 2)},
            {"da",("Deca",  2)},
            {"d", ("Deci" , 2)},
            {"c", ("Centi", 1)},
            {"m", ("Milli", 1)},
            {"µ", ("Micro", 2)},
            {"n", ("Nano" , 4)},
            {"p", ("Pico" , 6)},
            {"f", ("Femto", 7)},
            {"a", ("Atto" , 8)},
            {"z", ("Zepto", 9)},
            {"y", ("Yocto", 10)}
        };

        public void Execute(GeneratorExecutionContext context)
        {
            if (!(context.SyntaxContextReceiver is QuantityMetadataSyntaxReceiver quantitySyntax))
            {
                return;
            }

            //if (!Debugger.IsAttached)
            //{
            //    Debugger.Launch();
            //}

            StringBuilder quantityContainerBuilder = new StringBuilder();
            quantityContainerBuilder
                .AppendLine("using Quantify.NET.Quantities;")
                .AppendLine()
                .AppendLine("namespace Quantify.NET.Metadata.Models")
                .AppendLine("{")
                .AppendLine("\tinternal partial class QuantityContainer")
                .AppendLine("\t{");

            List<UnitContainerConstructionData> unitContainerConstructionDatas = new List<UnitContainerConstructionData>();

            foreach (var metadataSymbol in quantitySyntax.Classes)
            {
                var simpleQuantityName = metadataSymbol.Name.Replace("Metadata", string.Empty);
                var quantityTypeName = GetQuantityTypeName(simpleQuantityName, metadataSymbol);

                var unitContainerConstructionData = CreateUnitContainerConstructionData(metadataSymbol, simpleQuantityName, quantityTypeName);
                unitContainerConstructionDatas.Add(unitContainerConstructionData);

                AddQuantityFromMetadata(context, metadataSymbol, simpleQuantityName, quantityTypeName, unitContainerConstructionData.UnitContainerTypeName);
                AddQuantityToQuantityContainer(quantityContainerBuilder, metadataSymbol, simpleQuantityName, quantityTypeName);
            }

            Dictionary<string, UnitProperty[]> constructedUnits = new Dictionary<string, UnitProperty[]>();
            int unconstructableItems = 0;
            while (unitContainerConstructionDatas.Any())
            {
                var unitContainerConstructionData = unitContainerConstructionDatas[0];
                unitContainerConstructionDatas.RemoveAt(0);

                bool canConstruct = true;
                foreach (var dependency in unitContainerConstructionData.TypeDependencies)
                {
                    if (!constructedUnits.ContainsKey(dependency))
                    {
                        unitContainerConstructionDatas.Add(unitContainerConstructionData);
                        canConstruct = false;
                        break;
                    }
                }

                if (!canConstruct)
                {
                    if (unconstructableItems++ >= unitContainerConstructionDatas.Count)
                    {
                        break;
                    }

                    continue;
                }

                unconstructableItems = 0;

                var units = AddUnitContainerFromMetadata(context, unitContainerConstructionData, constructedUnits);
                constructedUnits.Add(unitContainerConstructionData.QuantityTypeName, units);
            }

            quantityContainerBuilder
                .AppendLine("\t}")
                .AppendLine("}");

            context.AddSource("QuantityContainer.cs", SourceText.From(quantityContainerBuilder.ToString(), Encoding.UTF8));
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new QuantityMetadataSyntaxReceiver());
        }

        private static string GetFileName(INamedTypeSymbol metadataSymbol, string simpleQuantityName)
        {
            StringBuilder quantityFileNameBuilder = new StringBuilder();
            quantityFileNameBuilder.Append(simpleQuantityName);

            if (metadataSymbol.IsGenericType)
            {
                quantityFileNameBuilder.Append("_Of");
                foreach (var typeParameter in metadataSymbol.TypeParameters)
                {
                    quantityFileNameBuilder.Append("_");
                    quantityFileNameBuilder.Append(typeParameter.Name);
                }
            }

            var quantityFileName = quantityFileNameBuilder.ToString();
            return quantityFileName;
        }

        private static string GetGenericTypeDefinitions(INamedTypeSymbol symbol)
        {
            if (!symbol.IsGenericType)
            {
                return string.Empty;
            }

            var definitionBuilder = new StringBuilder();

            definitionBuilder.Append("<");
            bool addComma = false;
            foreach (var typeParameter in symbol.TypeParameters)
            {
                if (addComma)
                {
                    definitionBuilder.Append(",");
                }

                definitionBuilder.Append(typeParameter.Name);
                addComma = true;
            }
            definitionBuilder.Append(">");

            return definitionBuilder.ToString();
        }

        private static string GetQuantityTypeName(string quantityName, INamedTypeSymbol symbol)
        {
            return $"{quantityName}{GetGenericTypeDefinitions(symbol)}";
        }

        private static string GetUnitPropertyName(string name)
        {
            var unitNameBuilder = new StringBuilder();

            var unitName = Regex.Replace(name, @"[\(\)-]", string.Empty);

            var parts = unitName.Split(' ');
            foreach (var part in parts)
            {
                if (string.IsNullOrWhiteSpace(part))
                {
                    continue;
                }

                var firstCharacter = char.ToUpper(part[0]);
                unitNameBuilder.Append(firstCharacter).Append(part.Substring(1));
            }

            return unitNameBuilder.ToString();
        }

        private void AddQuantityFromMetadata(GeneratorExecutionContext context, INamedTypeSymbol metadataSymbol, string simpleQuantityName, string quantityTypeName, string unitContainerTypeName)
        {
            var quantityFileName = GetFileName(metadataSymbol, simpleQuantityName);

            var quantityDefinition = GetQuantityDefinition(simpleQuantityName, metadataSymbol);

            Debug.WriteLine($"Adding {quantityFileName}.cs");

            var sourceCode = QuantitySourceCode
                .Replace("##DEFINITION##", quantityDefinition)
                .Replace("##TYPE##", quantityTypeName)
                .Replace("##UNIT_TYPE##", unitContainerTypeName)
                .Replace("##NAME##", simpleQuantityName)
                .Replace("##METADATA##", metadataSymbol.ToDisplayString());

            context.AddSource($"{quantityFileName}.cs", SourceText.From(sourceCode, Encoding.UTF8));
        }

        private void AddQuantityToQuantityContainer(StringBuilder quantityContainerBuilder, INamedTypeSymbol metadataSymbol, string simpleQuantityName, string quantityTypeName)
        {
            if (metadataSymbol.IsGenericType)
            {
                var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);
                quantityContainerBuilder
                    .AppendLine($"\t\tpublic {quantityTypeName} {simpleQuantityName}Of{genericTypeDefinition}()")
                    .Append(GetTypeConstraints(metadataSymbol))
                    .AppendLine("\t\t{ return default; }");
            }
            else
            {
                quantityContainerBuilder.Append($"\t\tinternal {quantityTypeName} {simpleQuantityName} ").AppendLine("{ get; set; }");
            }
        }

        private string CreateUnitProperty(string propertyName, string abbreviation, string unitContainerName, INamedTypeSymbol metadataSymbol, bool shouldReformat,
            string genericTypeDefinition, out string accessor)
        {
            StringBuilder propertyBuilder = new StringBuilder();
            StringBuilder propertyAccessorBuilder = new StringBuilder();

            propertyBuilder.AppendLine("\t\t/// <summary>")
                            .AppendLine($"\t\t/// {abbreviation}")
                            .AppendLine("\t\t/// </summary>");

            propertyBuilder
                .Append($"\t\tpublic static {unitContainerName}{genericTypeDefinition} {propertyName}")
                .Append(" => FromUnit(");

            propertyAccessorBuilder.Append($"{unitContainerName}{genericTypeDefinition}.{propertyName}");

            if (shouldReformat)
            {
                propertyBuilder
                    // Get the metadata
                    .Append($"{metadataSymbol.Name}{genericTypeDefinition}.Instance")
                    // call format method
                    .Append($".FormatUnitAbbreviation($\"{abbreviation}\")");
            }
            else
            {
                propertyBuilder.Append($"$\"{abbreviation}\"");
            }

            accessor = propertyAccessorBuilder.ToString();
            return propertyBuilder.Append(");").ToString();
        }

        private UnitProperty[] AddUnitContainerFromMetadata(GeneratorExecutionContext context, UnitContainerConstructionData unitContainerConstructionData, IReadOnlyDictionary<string, UnitProperty[]> constructedUnits)
        {
            Dictionary<string, (string Abbreviation, string PropertyAccessor, int Rank)> usedPropertyNames = new Dictionary<string, (string Abbreviation, string PropertyAccessor, int Rank)>();

            var metadataSymbol = unitContainerConstructionData.MetadataSymbol;
            var simpleQuantityName = unitContainerConstructionData.SimpleQuantityName;

            var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);

            var unitContainerName = $"{simpleQuantityName}Unit";
            var unitContainerType = metadataSymbol.IsGenericType ? $"{unitContainerName}{genericTypeDefinition}" : unitContainerName;
            var quantityType = metadataSymbol.IsGenericType ? $"{simpleQuantityName}{genericTypeDefinition}" : simpleQuantityName;

            StringBuilder unitContainer = new StringBuilder()
                .AppendLine($"using {metadataSymbol.ContainingNamespace};")
                .AppendLine("using Quantify.NET.Metadata.Models;")
                .AppendLine("using Quantify.NET.Helpers;")
                .AppendLine("using System;")
                .AppendLine()
                .AppendLine("namespace Quantify.NET.Quantities")
                .AppendLine("{")
                .AppendLine($"\tpublic readonly struct {unitContainerType}")
                .Append(GetTypeConstraints(metadataSymbol))
                .AppendLine("\t{")
                .AppendLine()
                .AppendLine($"\t\tinternal {unitContainerName}(string  abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine("\t\t\tAbbreviation = abbreviation;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine("\t\tpublic string Abbreviation { get; }")
                .AppendLine()
                .AppendLine($"\t\tprivate static {unitContainerType} FromUnit(string abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn new {unitContainerType}(abbreviation);")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static bool TryParse(string abbreviation, out {unitContainerType} unitDefinition)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\tif (QuantityConversionHelper.TryGetUnitDefinition(abbreviation, {quantityType}.Metadata, out _))")
                .AppendLine("\t\t\t{")
                .AppendLine("\t\t\t\tunitDefinition = FromUnit(abbreviation);")
                .AppendLine("\t\t\t\treturn true;")
                .AppendLine("\t\t\t}")
                .AppendLine("\t\t\tunitDefinition = default;")
                .AppendLine("\t\t\treturn false;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static {unitContainerType} Parse(string abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\tif (!TryParse(abbreviation, out var unitDefinition))")
                .AppendLine("\t\t\t{")
                .AppendLine($"\t\t\t\tthrow new ArgumentException($\"{{abbreviation}} is not recognized as a valid unit for {quantityType}.\");")
                .AppendLine("\t\t\t}")
                .AppendLine("\t\t\treturn unitDefinition;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static explicit operator {unitContainerType}(string abbreviation)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn Parse(abbreviation);")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic static implicit operator string({unitContainerType} unit)")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn unit.Abbreviation;")
                .AppendLine("\t\t}")
                .AppendLine()
                .AppendLine($"\t\tpublic override string ToString()")
                .AppendLine("\t\t{")
                .AppendLine($"\t\t\treturn Abbreviation;")
                .AppendLine("\t\t}")
                .AppendLine();

            int attributeRank = 0;

            foreach (var attribute in metadataSymbol.GetAttributes())
            {
                attributeRank++;

                switch (attribute.AttributeClass.ToDisplayString())
                {
                    //Add unit property from a unit definition
                    case "Quantify.NET.Attributes.UnitDefinitionAttribute":
                        {
                            var abbreviation = attribute.ConstructorArguments[0].Value.ToString();
                            abbreviation = Regex.Replace(abbreviation, "[\"]", "\\\"");

                            var name = attribute.ConstructorArguments[1].Value.ToString();
                            var unitPropertyName = GetUnitPropertyName(name);

                            var isSI = attribute.ConstructorArguments.Length == 2 && attribute.NamedArguments.Length == 0;

                            var prefixAllowed = (bool)(attribute.NamedArguments.SingleOrDefault(kv => kv.Key == "AllowPrefixes").Value.Value ?? false);
                            if (prefixAllowed)
                            {
                                foreach (var prefix in Prefixes)
                                {
                                    var prefixedPropertyName = GetUnitPropertyName($"{prefix.Value.Name}{name}");
                                    var prefixedAbbreviation = $"{prefix.Key}{abbreviation}";
                                    if (usedPropertyNames.ContainsKey(unitPropertyName))
                                    {
                                        Debug.WriteLine($"Skipped duplicate: {unitPropertyName}");
                                        continue;
                                    }

                                    unitContainer.AppendLine(CreateUnitProperty(prefixedPropertyName, prefixedAbbreviation, unitContainerName, metadataSymbol, metadataSymbol.IsGenericType, genericTypeDefinition, out var prefixAccessor));
                                    usedPropertyNames.Add(prefixedPropertyName, (prefixedAbbreviation, prefixAccessor, attributeRank + prefix.Value.Rank));
                                }
                            }

                            if (usedPropertyNames.ContainsKey(unitPropertyName))
                            {
                                Debug.WriteLine($"Skipped duplicate: {unitPropertyName}");
                                continue;
                            }

                            unitContainer.AppendLine(CreateUnitProperty(unitPropertyName, abbreviation, unitContainerName, metadataSymbol, metadataSymbol.IsGenericType, genericTypeDefinition, out var accessor));
                            usedPropertyNames.Add(unitPropertyName, (abbreviation, accessor, attributeRank));
                            break;
                        }
                    case "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute":
                        {
                            var numberOfCompositionParts = attribute.ConstructorArguments.Length / 2;

                            Dictionary<string, (string Abbreviation, int Rank)> unitBuilders = new Dictionary<string, (string Abbreviation, int Rank)>() { { "", ("", attributeRank) } };

                            var previousPower = 1;

                            for (int i = 0; i < numberOfCompositionParts; i++)
                            {
                                var type = attribute.ConstructorArguments[i * 2].Value.ToString();
                                if (type.StartsWith("Quantify.NET.Quantities."))
                                {
                                    type = type.Remove(0, "Quantify.NET.Quantities.".Length);
                                }

                                var explicitTypesArgument = attribute.NamedArguments.SingleOrDefault(kv => kv.Key == "ExplicitGenericTypes").Value;

                                var explicitGenericTypes = (explicitTypesArgument.IsNull ? ImmutableArray<TypedConstant>.Empty : explicitTypesArgument.Values)
                                    .Select(s => ((string)s.Value).Split(':'))
                                    .ToDictionary(k => k[0], v => v[1]);

                                var quantityPower = (int)(attribute.ConstructorArguments[(i * 2) + 1].Value ?? 1);

                                var units = new Dictionary<string, (string Abbreviation, int Rank)>();
                                foreach (var unit in constructedUnits[type])
                                {
                                    var power = quantityPower;

                                    var propertyNameBuilder = new StringBuilder();
                                    var abbreviationBuilder = new StringBuilder();
                                    if (power < 0 && previousPower > 0)
                                    {
                                        propertyNameBuilder.Append("Per");
                                    }

                                    abbreviationBuilder.Append(".");

                                    var abbreviation = unit.Abbreviation;
                                    foreach (var genericType in explicitGenericTypes)
                                    {
                                        abbreviation = Regex.Replace(abbreviation, $"(<|,| )({genericType.Key})(>|,| )", $"$1{genericType.Value}$3");
                                    }

                                    var match = Regex.Match(abbreviation, @"\^(?<POWER>-?[0-9]+)$");
                                    if (match.Success && Math.Abs(power) == 1)
                                    {
                                        power *= int.Parse(match.Groups["POWER"].Value);
                                        abbreviation = Regex.Replace(abbreviation, @"\^(?<POWER>-?[0-9]+)$", "");

                                        propertyNameBuilder.Append(unit.PropertyName);
                                        abbreviationBuilder.Append(abbreviation).Append($"^{power}");
                                    }
                                    else
                                    {
                                        var accessor = unit.Accessor;
                                        foreach (var genericType in explicitGenericTypes)
                                        {
                                            accessor = Regex.Replace(accessor, $"(<|,| )({genericType.Key})(>|,| )", $"$1{genericType.Value}$3");
                                        }

                                        propertyNameBuilder.Append(unit.PropertyName);
                                        abbreviationBuilder.Append("{").Append(accessor).Append("}");

                                        switch (power)
                                        {
                                            case 0:
                                            case 1:
                                                break;

                                            case -1:
                                                abbreviationBuilder.Append($"^{power}");
                                                break;

                                            case 2:
                                            case -2:
                                                propertyNameBuilder.Append("Squared");
                                                abbreviationBuilder.Append($"^{power}");
                                                break;

                                            case 3:
                                            case -3:
                                                propertyNameBuilder.Append("Cubed");
                                                abbreviationBuilder.Append($"^{power}");
                                                break;

                                            default:
                                                propertyNameBuilder.Append($"ToThe{Math.Abs(power)}thPower");
                                                abbreviationBuilder.Append($"^{power}");
                                                break;
                                        }
                                    }

                                    units.Add(propertyNameBuilder.ToString(), (abbreviationBuilder.ToString(), attributeRank + unit.Rank));
                                }

                                previousPower = quantityPower;

                                unitBuilders = unitBuilders.SelectMany(u => units.Select(u2 => new
                                {
                                    Name = u.Key + u2.Key,
                                    Abbreviation = u.Value.Abbreviation + u2.Value.Abbreviation,
                                    Rank = u.Value.Rank + u2.Value.Rank
                                })).ToDictionary(k => k.Name, v => (v.Abbreviation, v.Rank));
                            }

                            bool shouldReformat = (bool)(attribute.NamedArguments.SingleOrDefault(kv => kv.Key == "RequiresReformatOfAbbreviation").Value.Value ?? false);

                            foreach (var unitPropertyName in unitBuilders.OrderBy(r => r.Value.Rank).Take(1000)/*.OrderBy(r => r.Key)*/)
                            {
                                if (usedPropertyNames.ContainsKey(unitPropertyName.Key))
                                {
                                    Debug.WriteLine($"Skipped duplicate: {unitPropertyName.Key}");
                                    continue;
                                }

                                var unitPropertyAbbreviation = unitPropertyName.Value.Abbreviation.TrimStart('.');

                                //#if DEBUG
                                //                                unitContainer.AppendLine($"// Rank: {unitPropertyName.Value.Rank}");
                                //#endif
                                unitContainer.AppendLine(CreateUnitProperty(unitPropertyName.Key, unitPropertyAbbreviation, unitContainerName, metadataSymbol, shouldReformat, genericTypeDefinition, out var accessor));
                                usedPropertyNames.Add(unitPropertyName.Key, (unitPropertyAbbreviation, accessor, unitPropertyName.Value.Rank));
                            }
                            break;
                        }
                }
            }

            unitContainer
                .AppendLine("\t}")
                .AppendLine("}");

            var fileName = GetFileName(metadataSymbol, unitContainerName);

            context.AddSource($"{fileName}.cs", SourceText.From(unitContainer.ToString(), Encoding.UTF8));

            return usedPropertyNames.Select(kv => new UnitProperty() { PropertyName = kv.Key, Abbreviation = kv.Value.Abbreviation, Accessor = kv.Value.PropertyAccessor, Rank = kv.Value.Rank }).ToArray();
        }

        private UnitContainerConstructionData CreateUnitContainerConstructionData(INamedTypeSymbol metadataSymbol, string simpleQuantityName, string quantityTypeName)
        {
            var genericTypeDefinition = GetGenericTypeDefinitions(metadataSymbol);

            var unitContainerName = $"{simpleQuantityName}Unit";
            var unitContainerType = metadataSymbol.IsGenericType ? $"{unitContainerName}{genericTypeDefinition}" : unitContainerName;

            List<string> typeDependencies = new List<string>();

            foreach (var attribute in metadataSymbol.GetAttributes())
            {
                switch (attribute.AttributeClass.ToDisplayString())
                {
                    case "Quantify.NET.Attributes.UnitDefinitionFromCompositionAttribute":
                        var numberOfCompositionParts = attribute.ConstructorArguments.Length / 2;

                        for (int i = 0; i < numberOfCompositionParts; i++)
                        {
                            var type = attribute.ConstructorArguments[i * 2].Value.ToString();
                            if (type.StartsWith("Quantify.NET.Quantities."))
                            {
                                type = type.Remove(0, "Quantify.NET.Quantities.".Length);
                            }
                            typeDependencies.Add(type);
                        }
                        break;
                }
            }

            const string GENERIC_TYPE_PART = "<(?<GenericType>[a-zA-Z0-9 ]+,?)+>";
            var genericTypesMatch = Regex.Match(quantityTypeName, GENERIC_TYPE_PART);
            if (genericTypesMatch.Success)
            {
                var captures = genericTypesMatch.Groups["GenericType"].Captures.Count;
                var unconstructedGenericPart = $"<{new string(',', captures - 1)}>";
                quantityTypeName = Regex.Replace(quantityTypeName, GENERIC_TYPE_PART, unconstructedGenericPart);
            }

            return new UnitContainerConstructionData()
            {
                UnitContainerTypeName = unitContainerType,
                SimpleQuantityName = simpleQuantityName,
                QuantityTypeName = quantityTypeName,
                MetadataSymbol = metadataSymbol,
                TypeDependencies = typeDependencies.ToArray()
            };
        }

        private string GetQuantityDefinition(string quantityName, INamedTypeSymbol metadataSymbol)
        {
            var definitionBuilder = new StringBuilder();

            var quantityTypeName = GetQuantityTypeName(quantityName, metadataSymbol);

            definitionBuilder.Append($"public readonly partial struct {quantityTypeName}");
            definitionBuilder.AppendLine($" : IQuantity<{quantityTypeName}, ##UNIT_TYPE##, {metadataSymbol.ToDisplayString()}>");

            if (metadataSymbol.IsGenericType)
            {
                definitionBuilder.AppendLine(GetTypeConstraints(metadataSymbol));
            }

            return definitionBuilder.ToString();
        }

        private string GetTypeConstraints(INamedTypeSymbol metadataSymbol)
        {
            StringBuilder definitionBuilder = new StringBuilder();

            foreach (var typeParameter in metadataSymbol.TypeParameters)
            {
                if (HasTypeConstraints(typeParameter))
                {
                    definitionBuilder.Append($"\t\twhere {typeParameter.Name} :");
                    var constraints = new List<string>();

                    if (typeParameter.HasValueTypeConstraint)
                    {
                        constraints.Add("struct");
                    }

                    if (typeParameter.HasReferenceTypeConstraint)
                    {
                        constraints.Add("class");
                    }

                    if (typeParameter.HasUnmanagedTypeConstraint)
                    {
                        constraints.Add("unmanaged");
                    }

                    if (typeParameter.HasNotNullConstraint)
                    {
                        constraints.Add("notnull");
                    }

                    foreach (var typeConstraint in typeParameter.ConstraintTypes)
                    {
                        constraints.Add($" {typeConstraint.ToDisplayString()}");
                    }

                    if (typeParameter.HasConstructorConstraint)
                    {
                        constraints.Add("new()");
                    }

                    definitionBuilder.AppendLine(string.Join(", ", constraints));
                }
            }

            return definitionBuilder.ToString();
        }

        private bool HasTypeConstraints(ITypeParameterSymbol typeParameterSymbol)
        {
            return
                typeParameterSymbol.HasReferenceTypeConstraint ||
                typeParameterSymbol.HasValueTypeConstraint ||
                typeParameterSymbol.HasConstructorConstraint ||
                typeParameterSymbol.HasNotNullConstraint ||
                typeParameterSymbol.HasUnmanagedTypeConstraint ||
                !typeParameterSymbol.ConstraintTypes.IsEmpty;
        }

        private class UnitContainerConstructionData
        {
            public INamedTypeSymbol MetadataSymbol { get; set; }

            public string QuantityTypeName { get; internal set; }
            public string SimpleQuantityName { get; set; }

            public string[] TypeDependencies { get; set; }
            public string UnitContainerTypeName { get; set; }
        }

        private class UnitProperty
        {
            public string Abbreviation { get; set; }
            public string PropertyName { get; set; }
            public string Accessor { get; set; }
            public int Rank { get; set; }
        }
    }
}