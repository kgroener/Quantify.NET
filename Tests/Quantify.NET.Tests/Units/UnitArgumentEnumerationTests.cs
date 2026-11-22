using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using Quantify.NET.Quantities.Units;
using Quantify.NET.Quantities.Units.Base;

namespace Quantify.NET.Tests.Units
{
    public class UnitArgumentEnumerationTests
    {
        private static readonly Source First = new("a", "b");
        private static readonly Source Second = new("1", "2", "3");
        private static readonly Source Third = new("x", "y");
        private static readonly Source Empty = new();

        [SetUp]
        public void ResetSources()
        {
            First.Reset();
            Second.Reset();
            Third.Reset();
            Empty.Reset();
        }

        [Test]
        public void GetArguments_YieldsBeforeExhaustingSources_AndDisposesOnEarlyStop()
        {
            using (var arguments = GetArguments(typeof(FirstUnits), typeof(SecondUnits), typeof(ThirdUnits)).GetEnumerator())
            {
                Assert.That(arguments.MoveNext(), Is.True);
                Assert.That(arguments.Current, Is.EqualTo(new object[] { "a", "1", "x" }));
                Assert.That(new[] { First.ItemsRead, Second.ItemsRead, Third.ItemsRead }, Is.EqualTo(new[] { 1, 1, 1 }));

                Assert.That(arguments.MoveNext(), Is.True);
                Assert.That(arguments.Current, Is.EqualTo(new object[] { "a", "1", "y" }));
                Assert.That(new[] { First.ItemsRead, Second.ItemsRead, Third.ItemsRead }, Is.EqualTo(new[] { 1, 1, 2 }));
            }

            Assert.That(new[] { First.Disposals, Second.Disposals, Third.Disposals }, Is.EqualTo(new[] { 1, 1, 1 }));
        }

        [Test]
        public void GetArguments_EnumeratesEachInputOnce_AndPreservesProductOrder()
        {
            var actual = GetArguments(typeof(FirstUnits), typeof(SecondUnits), typeof(ThirdUnits))
                .Select(arguments => string.Join("", arguments))
                .ToArray();

            Assert.That(actual, Is.EqualTo(new[] { "a1x", "a1y", "a2x", "a2y", "a3x", "a3y", "b1x", "b1y", "b2x", "b2y", "b3x", "b3y" }));
            Assert.That(new[] { First.Starts, Second.Starts, Third.Starts }, Is.EqualTo(new[] { 1, 1, 1 }));
            Assert.That(new[] { First.ItemsRead, Second.ItemsRead, Third.ItemsRead }, Is.EqualTo(new[] { 2, 3, 2 }));
            Assert.That(new[] { First.Disposals, Second.Disposals, Third.Disposals }, Is.EqualTo(new[] { 1, 1, 1 }));
        }

        [Test]
        public void GetArguments_EmptyInputStopsWithoutExhaustingOtherSources()
        {
            var actual = GetArguments(typeof(FirstUnits), typeof(EmptyUnits), typeof(ThirdUnits)).ToArray();

            Assert.That(actual, Is.Empty);
            Assert.That(First.ItemsRead, Is.EqualTo(1));
            Assert.That(First.Disposals, Is.EqualTo(1));
            Assert.That(Empty.Starts, Is.EqualTo(1));
            Assert.That(Empty.Disposals, Is.EqualTo(1));
            Assert.That(Third.Starts, Is.Zero);
        }

        [Test]
        public void GetArguments_NoInputsReturnsOneEmptyArgumentArray()
        {
            var actual = GetArguments().ToArray();

            Assert.That(actual, Has.Length.EqualTo(1));
            Assert.That(actual[0], Is.Empty);
        }

        private static IEnumerable<object[]> GetArguments(params Type[] types)
        {
            var method = typeof(Unit<LengthUnit>).GetMethod("GetArguments", BindingFlags.NonPublic | BindingFlags.Static)!;
            return (IEnumerable<object[]>)method.Invoke(null, new object[] { types })!;
        }

        private sealed class FirstUnits
        {
            public static IEnumerable<object> EnumerateUnits() => First.Enumerate();
        }

        private sealed class SecondUnits
        {
            public static IEnumerable<object> EnumerateUnits() => Second.Enumerate();
        }

        private sealed class ThirdUnits
        {
            public static IEnumerable<object> EnumerateUnits() => Third.Enumerate();
        }

        private sealed class EmptyUnits
        {
            public static IEnumerable<object> EnumerateUnits() => Empty.Enumerate();
        }

        private sealed class Source(params string[] values)
        {
            public int Starts { get; private set; }
            public int ItemsRead { get; private set; }
            public int Disposals { get; private set; }

            public void Reset()
            {
                Starts = 0;
                ItemsRead = 0;
                Disposals = 0;
            }

            public IEnumerable<object> Enumerate()
            {
                Starts++;
                try
                {
                    foreach (var value in values)
                    {
                        ItemsRead++;
                        yield return value;
                    }
                }
                finally
                {
                    Disposals++;
                }
            }
        }
    }
}
