using System;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    internal static class Constants
    {
        public static readonly Type IntermediateType = typeof(IntermediateComposedUnit<,>);
        public static readonly Type NoneType = typeof(None);

        public static readonly Type[] CompositeTypes =
        [
            typeof(ICompositeUnit<,>),
            typeof(ICompositeUnit<,,>),
        ];
    }
}
