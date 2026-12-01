using System;
using Quantify.NET.Quantities.Units.Base.Composition;
using Quantify.NET.Quantities.Units.Base.Composition.Contracts;

namespace Quantify.NET.Quantities.Units.Base
{
    internal static class Constants
    {
        public static readonly char[] PowerCharacters = new[] { '-', '^', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '⁻', '⁰', '¹', '²', '³', '⁴', '⁵', '⁶', '⁷', '⁸', '⁹' };
        public static readonly char[] CompositionCharacters = new[] { '.', '/' };

        public static readonly Type NoneType = typeof(None);

        public static readonly Type[] IntermediateTypes =
        [
            typeof(IntermediateComposedUnit<,>),
            typeof(IntermediateComposedUnit<,,>),
        ];

        public static readonly Type[] CompositeTypes =
        [
            typeof(ICompositeUnit<,>),
            typeof(ICompositeUnit<,,>),
            typeof(ICompositeUnit<,,,>),
        ];
    }
}
