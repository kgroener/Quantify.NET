using Microsoft.CodeAnalysis;
using System;
using System.Buffers;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Quantify.NET.SourceGenerator
{
    internal static class ITypeSymbolExtensions
    {
        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> has or inherits from a specified type.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="name">The full name of the type to check for inheritance.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> is or inherits from <paramref name="name"/>.</returns>
        public static bool HasOrInheritsFromFullyQualifiedMetadataName(this ITypeSymbol typeSymbol, string name)
        {
            for (ITypeSymbol? currentType = typeSymbol; currentType is not null; currentType = currentType.BaseType)
            {
                if (currentType.HasFullyQualifiedMetadataName(name))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> has or inherits from a specified type.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="baseTypeSymbol">The type to check for inheritance.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> is or inherits from <paramref name="baseTypeSymbol"/>.</returns>
        public static bool HasOrInheritsFromType(this ITypeSymbol typeSymbol, ITypeSymbol baseTypeSymbol)
        {
            for (ITypeSymbol? currentType = typeSymbol; currentType is not null; currentType = currentType.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(currentType, baseTypeSymbol))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> inherits from a specified type.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="name">The full name of the type to check for inheritance.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> inherits from <paramref name="name"/>.</returns>
        public static bool InheritsFromFullyQualifiedMetadataName(this ITypeSymbol typeSymbol, string name)
        {
            INamedTypeSymbol? baseType = typeSymbol.BaseType;

            while (baseType is not null)
            {
                if (baseType.HasFullyQualifiedMetadataName(name))
                {
                    return true;
                }

                baseType = baseType.BaseType;
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> inherits from a specified type.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="baseTypeSymbol">The <see cref="ITypeSymbol"/> instance to check for inheritance from.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> inherits from <paramref name="baseTypeSymbol"/>.</returns>
        public static bool InheritsFromType(this ITypeSymbol typeSymbol, ITypeSymbol baseTypeSymbol)
        {
            INamedTypeSymbol? currentBaseTypeSymbol = typeSymbol.BaseType;

            while (currentBaseTypeSymbol is not null)
            {
                if (SymbolEqualityComparer.Default.Equals(currentBaseTypeSymbol, baseTypeSymbol))
                {
                    return true;
                }

                currentBaseTypeSymbol = currentBaseTypeSymbol.BaseType;
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> implements an interface with a specified name.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="name">The full name of the type to check for interface implementation.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> has an interface with the specified name.</returns>
        public static bool HasInterfaceWithFullyQualifiedMetadataName(this ITypeSymbol typeSymbol, string name)
        {
            foreach (INamedTypeSymbol interfaceType in typeSymbol.AllInterfaces)
            {
                if (interfaceType.HasFullyQualifiedMetadataName(name))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> has or inherits a specified attribute.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="predicate">The predicate used to match available attributes.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> has an attribute matching <paramref name="predicate"/>.</returns>
        public static bool HasOrInheritsAttribute(this ITypeSymbol typeSymbol, Func<AttributeData, bool> predicate)
        {
            for (ITypeSymbol? currentType = typeSymbol; currentType is not null; currentType = currentType.BaseType)
            {
                if (currentType.GetAttributes().Any(predicate))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> has or inherits a specified attribute.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="name">The name of the attribute to look for.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> has an attribute with the specified type name.</returns>
        public static bool HasOrInheritsAttributeWithFullyQualifiedMetadataName(this ITypeSymbol typeSymbol, string name)
        {
            for (ITypeSymbol? currentType = typeSymbol; currentType is not null; currentType = currentType.BaseType)
            {
                if (currentType.HasAttributeWithFullyQualifiedMetadataName(name))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> has or inherits a specified attribute.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="baseTypeSymbol">The <see cref="ITypeSymbol"/> instane to check for inheritance from.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> has or inherits an attribute of type <paramref name="baseTypeSymbol"/>.</returns>
        public static bool HasOrInheritsAttributeWithType(this ITypeSymbol typeSymbol, ITypeSymbol baseTypeSymbol)
        {
            for (ITypeSymbol? currentType = typeSymbol; currentType is not null; currentType = currentType.BaseType)
            {
                if (currentType.HasAttributeWithType(baseTypeSymbol))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Checks whether or not a given <see cref="ITypeSymbol"/> inherits a specified attribute.
        /// If the type has no base type, this method will automatically handle that and return <see langword="false"/>.
        /// </summary>
        /// <param name="typeSymbol">The target <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="name">The name of the attribute to look for.</param>
        /// <returns>Whether or not <paramref name="typeSymbol"/> has an attribute with the specified type name.</returns>
        public static bool InheritsAttributeWithFullyQualifiedMetadataName(this ITypeSymbol typeSymbol, string name)
        {
            if (typeSymbol.BaseType is INamedTypeSymbol baseTypeSymbol)
            {
                return HasOrInheritsAttributeWithFullyQualifiedMetadataName(baseTypeSymbol, name);
            }

            return false;
        }

        public static string GetFullNamespace(this INamedTypeSymbol symbol)
        {
            static void BuildFrom(ISymbol? symbol, in ImmutableArrayBuilder<char> builder)
            {
                switch (symbol)
                {
                    // Namespaces that are nested also append a leading '.'
                    case INamespaceSymbol { ContainingNamespace.IsGlobalNamespace: false }:
                        BuildFrom(symbol.ContainingNamespace, in builder);
                        builder.Add('.');
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Other namespaces (ie. the one right before global) skip the leading '.'
                    case INamespaceSymbol { IsGlobalNamespace: false }:
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Types with no namespace just have their metadata name directly written
                    case ITypeSymbol { ContainingSymbol: INamespaceSymbol { IsGlobalNamespace: true } }:
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Types with a containing non-global namespace also append a leading '.'
                    case ITypeSymbol { ContainingSymbol: INamespaceSymbol namespaceSymbol }:
                        BuildFrom(namespaceSymbol, in builder);
                        builder.Add('.');
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Nested types append a leading '+'
                    case ITypeSymbol { ContainingSymbol: ITypeSymbol typeSymbol }:
                        BuildFrom(typeSymbol, in builder);
                        builder.Add('+');
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;
                    default:
                        break;
                }
            }

            using ImmutableArrayBuilder<char> builder = ImmutableArrayBuilder<char>.Rent();
            BuildFrom(symbol.ContainingNamespace, builder);

            return builder.ToString();
        }

        /// <summary>
        /// Checks whether or not a given type symbol has a specified fully qualified metadata name.
        /// </summary>
        /// <param name="symbol">The input <see cref="ITypeSymbol"/> instance to check.</param>
        /// <param name="name">The full name to check.</param>
        /// <returns>Whether <paramref name="symbol"/> has a full name equals to <paramref name="name"/>.</returns>
        public static bool HasFullyQualifiedMetadataName(this ITypeSymbol symbol, string name)
        {
            using ImmutableArrayBuilder<char> builder = ImmutableArrayBuilder<char>.Rent();

            symbol.AppendFullyQualifiedMetadataName(in builder);

            return builder.WrittenSpan.SequenceEqual(name.AsSpan());
        }

        /// <summary>
        /// Gets the fully qualified metadata name for a given <see cref="ITypeSymbol"/> instance.
        /// </summary>
        /// <param name="symbol">The input <see cref="ITypeSymbol"/> instance.</param>
        /// <returns>The fully qualified metadata name for <paramref name="symbol"/>.</returns>
        public static string GetFullyQualifiedMetadataName(this ITypeSymbol symbol)
        {
            using ImmutableArrayBuilder<char> builder = ImmutableArrayBuilder<char>.Rent();

            symbol.AppendFullyQualifiedMetadataName(in builder);

            return builder.ToString();
        }

        /// <summary>
        /// Appends the fully qualified metadata name for a given symbol to a target builder.
        /// </summary>
        /// <param name="symbol">The input <see cref="ITypeSymbol"/> instance.</param>
        /// <param name="builder">The target <see cref="ImmutableArrayBuilder{T}"/> instance.</param>
        private static void AppendFullyQualifiedMetadataName(this ITypeSymbol symbol, in ImmutableArrayBuilder<char> builder)
        {
            static void BuildFrom(ISymbol? symbol, in ImmutableArrayBuilder<char> builder)
            {
                switch (symbol)
                {
                    // Namespaces that are nested also append a leading '.'
                    case INamespaceSymbol { ContainingNamespace.IsGlobalNamespace: false }:
                        BuildFrom(symbol.ContainingNamespace, in builder);
                        builder.Add('.');
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Other namespaces (ie. the one right before global) skip the leading '.'
                    case INamespaceSymbol { IsGlobalNamespace: false }:
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Types with no namespace just have their metadata name directly written
                    case ITypeSymbol { ContainingSymbol: INamespaceSymbol { IsGlobalNamespace: true } }:
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Types with a containing non-global namespace also append a leading '.'
                    case ITypeSymbol { ContainingSymbol: INamespaceSymbol namespaceSymbol }:
                        BuildFrom(namespaceSymbol, in builder);
                        builder.Add('.');
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;

                    // Nested types append a leading '+'
                    case ITypeSymbol { ContainingSymbol: ITypeSymbol typeSymbol }:
                        BuildFrom(typeSymbol, in builder);
                        builder.Add('+');
                        builder.AddRange(symbol.MetadataName.AsSpan());
                        break;
                    default:
                        break;
                }
            }

            BuildFrom(symbol, in builder);
        }
    }

    internal ref struct ImmutableArrayBuilder<T>
    {
        /// <summary>
        /// The rented <see cref="Writer"/> instance to use.
        /// </summary>
        private Writer? writer;

        /// <summary>
        /// Creates a <see cref="ImmutableArrayBuilder{T}"/> value with a pooled underlying data writer.
        /// </summary>
        /// <returns>A <see cref="ImmutableArrayBuilder{T}"/> instance to write data to.</returns>
        public static ImmutableArrayBuilder<T> Rent()
        {
            return new(new Writer());
        }

        /// <summary>
        /// Creates a new <see cref="ImmutableArrayBuilder{T}"/> object with the specified parameters.
        /// </summary>
        /// <param name="writer">The target data writer to use.</param>
        private ImmutableArrayBuilder(Writer writer)
        {
            this.writer = writer;
        }

        /// <inheritdoc cref="ImmutableArray{T}.Builder.Count"/>
        public readonly int Count
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => this.writer!.Count;
        }

        /// <summary>
        /// Gets the data written to the underlying buffer so far, as a <see cref="ReadOnlySpan{T}"/>.
        /// </summary>
        public readonly ReadOnlySpan<T> WrittenSpan
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => this.writer!.WrittenSpan;
        }

        /// <inheritdoc cref="ImmutableArray{T}.Builder.Add(T)"/>
        public readonly void Add(T item)
        {
            this.writer!.Add(item);
        }

        /// <summary>
        /// Adds the specified items to the end of the array.
        /// </summary>
        /// <param name="items">The items to add at the end of the array.</param>
        public readonly void AddRange(scoped ReadOnlySpan<T> items)
        {
            this.writer!.AddRange(items);
        }

        /// <inheritdoc cref="ImmutableArray{T}.Builder.ToImmutable"/>
        public readonly ImmutableArray<T> ToImmutable()
        {
            T[] array = this.writer!.WrittenSpan.ToArray();

            return Unsafe.As<T[], ImmutableArray<T>>(ref array);
        }

        /// <inheritdoc cref="ImmutableArray{T}.Builder.ToArray"/>
        public readonly T[] ToArray()
        {
            return this.writer!.WrittenSpan.ToArray();
        }

        /// <summary>
        /// Gets an <see cref="IEnumerable{T}"/> instance for the current builder.
        /// </summary>
        /// <returns>An <see cref="IEnumerable{T}"/> instance for the current builder.</returns>
        /// <remarks>
        /// The builder should not be mutated while an enumerator is in use.
        /// </remarks>
        public readonly IEnumerable<T> AsEnumerable()
        {
            return this.writer!;
        }

        /// <inheritdoc/>
        public override readonly string ToString()
        {
            return this.writer!.WrittenSpan.ToString();
        }

        /// <inheritdoc cref="IDisposable.Dispose"/>
        public void Dispose()
        {
            Writer? writer = this.writer;

            this.writer = null;

            writer?.Dispose();
        }

        /// <summary>
        /// A class handling the actual buffer writing.
        /// </summary>
        private sealed class Writer : ICollection<T>, IDisposable
        {
            /// <summary>
            /// The underlying <typeparamref name="T"/> array.
            /// </summary>
            private T?[]? array;

            /// <summary>
            /// The starting offset within <see cref="array"/>.
            /// </summary>
            private int index;

            /// <summary>
            /// Creates a new <see cref="Writer"/> instance with the specified parameters.
            /// </summary>
            public Writer()
            {
                this.array = ArrayPool<T?>.Shared.Rent(typeof(T) == typeof(char) ? 1024 : 8);
                this.index = 0;
            }

            /// <inheritdoc cref="ImmutableArrayBuilder{T}.Count"/>
            public int Count
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => this.index;
            }

            /// <inheritdoc cref="ImmutableArrayBuilder{T}.WrittenSpan"/>
            public ReadOnlySpan<T> WrittenSpan
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => new(this.array!, 0, this.index);
            }

            /// <inheritdoc/>
            bool ICollection<T>.IsReadOnly => true;

            /// <inheritdoc cref="ImmutableArrayBuilder{T}.Add"/>
            public void Add(T value)
            {
                EnsureCapacity(1);

                this.array![this.index++] = value;
            }

            /// <inheritdoc cref="ImmutableArrayBuilder{T}.AddRange"/>
            public void AddRange(ReadOnlySpan<T> items)
            {
                EnsureCapacity(items.Length);

                items.CopyTo(this.array.AsSpan(this.index)!);

                this.index += items.Length;
            }

            /// <inheritdoc/>
            public void Dispose()
            {
                T?[]? array = this.array;

                this.array = null;

                if (array is not null)
                {
                    ArrayPool<T?>.Shared.Return(array, clearArray: typeof(T) != typeof(char));
                }
            }

            /// <inheritdoc/>
            void ICollection<T>.Clear()
            {
                throw new NotSupportedException();
            }

            /// <inheritdoc/>
            bool ICollection<T>.Contains(T item)
            {
                throw new NotSupportedException();
            }

            /// <inheritdoc/>
            void ICollection<T>.CopyTo(T[] array, int arrayIndex)
            {
                Array.Copy(this.array!, 0, array, arrayIndex, this.index);
            }

            /// <inheritdoc/>
            IEnumerator<T> IEnumerable<T>.GetEnumerator()
            {
                T?[] array = this.array!;
                int length = this.index;

                for (int i = 0; i < length; i++)
                {
                    yield return array[i]!;
                }
            }

            /// <inheritdoc/>
            IEnumerator IEnumerable.GetEnumerator()
            {
                return ((IEnumerable<T>)this).GetEnumerator();
            }

            /// <inheritdoc/>
            bool ICollection<T>.Remove(T item)
            {
                throw new NotSupportedException();
            }

            /// <summary>
            /// Ensures that <see cref="array"/> has enough free space to contain a given number of new items.
            /// </summary>
            /// <param name="requestedSize">The minimum number of items to ensure space for in <see cref="array"/>.</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            private void EnsureCapacity(int requestedSize)
            {
                if (requestedSize > this.array!.Length - this.index)
                {
                    ResizeBuffer(requestedSize);
                }
            }

            /// <summary>
            /// Resizes <see cref="array"/> to ensure it can fit the specified number of new items.
            /// </summary>
            /// <param name="sizeHint">The minimum number of items to ensure space for in <see cref="array"/>.</param>
            [MethodImpl(MethodImplOptions.NoInlining)]
            private void ResizeBuffer(int sizeHint)
            {
                int minimumSize = this.index + sizeHint;

                T?[] oldArray = this.array!;
                T?[] newArray = ArrayPool<T?>.Shared.Rent(minimumSize);

                Array.Copy(oldArray, newArray, this.index);

                this.array = newArray;

                ArrayPool<T?>.Shared.Return(oldArray, clearArray: typeof(T) != typeof(char));
            }
        }
    }
}
