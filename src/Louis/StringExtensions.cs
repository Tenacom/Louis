// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Louis;

/// <summary>
/// Provides extension methods for strings.
/// </summary>
// Classic extension methods: CA1062 ignores NotNullWhen on the receiver of a block.
public static class StringExtensions
{
    /// <summary>
    /// Determines whether a string is <see langword="null"/> or empty.
    /// </summary>
    /// <param name="this">The string to test.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="this"/> is <see langword="null"/> or empty;
    /// otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>
    /// <para>When the method returns <see langword="false"/>, the compiler treats <paramref name="this"/>
    /// as not <see langword="null"/>, whatever the target framework of the calling project.</para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsNullOrEmpty([NotNullWhen(false)] this string? @this)
        => string.IsNullOrEmpty(@this);

    /// <summary>
    /// Determines whether a string is <see langword="null"/>, is empty, or consists only of white-space characters.
    /// </summary>
    /// <param name="this">The string to test.</param>
    /// <returns>
    /// <see langword="true"/> if <paramref name="this"/> is <see langword="null"/>, is empty,
    /// or consists only of white-space characters; otherwise, <see langword="false"/>.
    /// </returns>
    /// <remarks>
    /// <para>When the method returns <see langword="false"/>, the compiler treats <paramref name="this"/>
    /// as not <see langword="null"/>, whatever the target framework of the calling project.</para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool IsNullOrWhiteSpace([NotNullWhen(false)] this string? @this)
        => string.IsNullOrWhiteSpace(@this);
}
