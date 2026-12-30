// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER

using System;
using System.Runtime.CompilerServices;
using System.Text;
using Louis.Diagnostics;

namespace Louis.Text;

#pragma warning disable CA1815 // Override equals and operator equals on value types - They would never be used anyway
// We don't decide the shape of the APIs here, the compiler does.
#pragma warning disable RS0027 // API with optional parameter(s) should have the most parameters amongst its public overloads

/// <summary>
/// <para>Provides an interpolated string handler that only performs formatting if a given condition is <see langword="false"/>.</para>
/// <para>This type is not available in the <c>netstandard</c> and .NET Framework builds of <c>Louis</c>,
/// because their BCL has no <see cref="StringBuilder.AppendInterpolatedStringHandler"/>.</para>
/// <para>This type is only meant to be used by compiler-generated code. As such, it performs no parameter validation whatsoever.</para>
/// </summary>
/// <example>
/// <para>The following code shows how this type can be used as an interpolated string handler:</para>
/// <code>
/// using System;
/// using System.Runtime.CompilerServices;
///
/// public static class ConsoleUtility
/// {
///     // Write a message to the console only if condition is false.
///     // Usage example: ConsoleUtility.WriteLineUnless(myVar > 0, $"{nameof(myVar)} is {myVar} but should be greater than zero.");
///     // String interpolation will only take place if necessary.
///     public static void WriteLineUnless(
///         bool condition,
///         [InterpolatedStringHandlerArgument(nameof(condition))] ref FalseConditionInterpolatedStringHandler message)
///     {
///         if (!condition)
///         {
///             Console.WriteLine(message.ToStringAndClear());
///         }
///     }
/// }
/// </code>
/// </example>
[InterpolatedStringHandler]
public struct FalseConditionInterpolatedStringHandler
{
    private StringBuilder? _builder;
    private StringBuilder.AppendInterpolatedStringHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="FalseConditionInterpolatedStringHandler"/> struct.
    /// </summary>
    /// <param name="literalLength">The number of constant characters outside of interpolation expressions
    /// in the interpolated string.</param>
    /// <param name="formattedCount">The number of interpolation expressions in the interpolated string.</param>
    /// <param name="condition">The condition that determines whether formatting will actually take place.</param>
    /// <param name="shouldAppend">A value indicating whether formatting should proceed.</param>
    /// <remarks>
    /// <para>This constructor is only intended to be called by compiler-generated code.
    /// As such, it doesn't perform argument validation.</para>
    /// </remarks>
    public FalseConditionInterpolatedStringHandler(
        int literalLength,
        int formattedCount,
        bool condition,
        out bool shouldAppend)
    {
        shouldAppend = !condition;
        if (!shouldAppend)
        {
            return;
        }

        var builder = new StringBuilder();
        _handler = new(literalLength, formattedCount, builder);
        _builder = builder;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="FalseConditionInterpolatedStringHandler"/> struct,
    /// with the value of a Boolean parameter as the condition.
    /// </summary>
    /// <param name="literalLength">The number of constant characters outside of interpolation expressions
    /// in the interpolated string.</param>
    /// <param name="formattedCount">The number of interpolation expressions in the interpolated string.</param>
    /// <param name="param">The <see cref="Param{T}"/> whose value determines whether formatting will actually take place.</param>
    /// <param name="shouldAppend">A value indicating whether formatting should proceed.</param>
    /// <remarks>
    /// <para>This constructor is only intended to be called by compiler-generated code.
    /// As such, it doesn't perform argument validation.</para>
    /// </remarks>
    public FalseConditionInterpolatedStringHandler(
        int literalLength,
        int formattedCount,
        Param<bool> param,
        out bool shouldAppend)
        : this(literalLength, formattedCount, param.Value, out shouldAppend)
    {
    }

    /// <summary>
    /// Extracts the built string and frees any allocated memory.
    /// </summary>
    /// <returns>The built string.</returns>
    public string ToStringAndClear()
    {
        if (_builder is null)
        {
            return string.Empty;
        }

        var message = _builder.ToString();
        this = default;
        return message;
    }

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendLiteral(string)"/>
    public void AppendLiteral(string value) => _handler.AppendLiteral(value);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T)"/>
    public void AppendFormatted<T>(T value) => _handler.AppendFormatted(value);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T, string?)"/>
    public void AppendFormatted<T>(T value, string? format) => _handler.AppendFormatted(value, format);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T, int)"/>
    public void AppendFormatted<T>(T value, int alignment) => _handler.AppendFormatted(value, alignment);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T, int, string?)"/>
    public void AppendFormatted<T>(T value, int alignment, string? format)
        => _handler.AppendFormatted(value, alignment, format);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted(ReadOnlySpan{char})"/>
    public void AppendFormatted(ReadOnlySpan<char> value) => _handler.AppendFormatted(value);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted(ReadOnlySpan{char}, int, string?)"/>
    // ReSharper disable once MethodOverloadWithOptionalParameter // the compiler reaches it with named arguments, as in the BCL
    public void AppendFormatted(ReadOnlySpan<char> value, int alignment = 0, string? format = null)
        => _handler.AppendFormatted(value, alignment, format);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted(string?)"/>
    public void AppendFormatted(string? value) => _handler.AppendFormatted(value);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted(string?, int, string?)"/>
    // ReSharper disable once MethodOverloadWithOptionalParameter // the compiler reaches it with named arguments, as in the BCL
    public void AppendFormatted(string? value, int alignment = 0, string? format = null)
        => _handler.AppendFormatted(value, alignment, format);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted(object?, int, string?)"/>
    public void AppendFormatted(object? value, int alignment = 0, string? format = null)
        => _handler.AppendFormatted(value, alignment, format);
}

#endif
