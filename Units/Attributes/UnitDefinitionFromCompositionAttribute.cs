using System;

namespace Apocalibs.Units.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class UnitDefinitionFromCompositionAttribute : Attribute
    {
        public UnitDefinitionFromCompositionAttribute(Type type1, int power1)
        {
        }

        public UnitDefinitionFromCompositionAttribute(Type type1, int power1, Type type2, int power2)
        {
        }

        public UnitDefinitionFromCompositionAttribute(Type type1, int power1, Type type2, int power2, Type type3, int power3)
        {
        }

        public UnitDefinitionFromCompositionAttribute(Type type1, int power1, Type type2, int power2, Type type3, int power3, Type type4, int power4)
        {
        }
    }
}