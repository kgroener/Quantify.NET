using System;

namespace Quantify.NET.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class UnitDefinitionFromCompositionAttribute : Attribute
    {
        public UnitDefinitionFromCompositionAttribute(Type type1, int power1)
        {
            Components = new[] { (type1, power1) };
        }

        public UnitDefinitionFromCompositionAttribute(Type type1, int power1, Type type2, int power2)
        {
            Components = new[] { (type1, power1), (type2, power2) };
        }

        public UnitDefinitionFromCompositionAttribute(Type type1, int power1, Type type2, int power2, Type type3, int power3)
        {
            Components = new[] { (type1, power1), (type2, power2), (type3, power3) };
        }

        public UnitDefinitionFromCompositionAttribute(Type type1, int power1, Type type2, int power2, Type type3, int power3, Type type4, int power4)
        {
            Components = new[] { (type1, power1), (type2, power2), (type3, power3), (type4, power4) };
        }

        public (Type Type, int Power)[] Components { get; }

        public bool RequiresReformatOfAbbreviation { get; set; }

        public string[] ExplicitGenericTypes { get; set; }
    }
}