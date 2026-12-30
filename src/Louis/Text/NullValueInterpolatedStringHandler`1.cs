// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER

using System;
using System.Runtime.CompilerServices;
using System.Text;

namespace Louis.Text;

#pragma warning disable CA1815 // Override equals and operator equals on value types - They would never be used anyway
// We don't decide the shape of the APIs here, the compiler does.
#pragma warning disable RS0027 // API with optional parameter(s) should have the most parameters amongst its public overloads

/// <summary>
/// Provides an interpolated string handler that formats the string only if a given value is <see langword="null"/>.
/// </summary>
/// <typeparam name="T">The type of the value. For a nullable value type, this is the nullable type itself, such as <c>int?</c>.</typeparam>
/// <remarks>
/// <para>When the value is not <see langword="null"/>, the expressions inside the interpolated string are not evaluated.
/// A method called in one of them does not run.</para>
/// <para>To take an interpolated string through this type, a method declares a parameter of this type.
/// An <see cref="InterpolatedStringHandlerArgumentAttribute"/> on that parameter names the parameter that holds the value.</para>
/// <para>The method calls <see cref="ToStringAndClear"/> to get the formatted string.
/// It calls no other member of this type, because the compiler generates those calls.</para>
/// <para>This type is not available in the <c>netstandard</c> and .NET Framework builds of <c>Louis</c>,
/// because their BCL has no <see cref="StringBuilder.AppendInterpolatedStringHandler"/>.</para>
/// </remarks>
/// <example>
/// <para>The following code declares a method that writes a message only if a value is <see langword="null"/>, and calls it:</para>
/// <code>
/// public static void WriteLineIfNull&lt;T&gt;(
///     T? value,
///     [InterpolatedStringHandlerArgument(nameof(value))] ref NullValueInterpolatedStringHandler&lt;T&gt; message)
/// {
///     if (value is null)
///     {
///         Console.WriteLine(message.ToStringAndClear());
///     }
/// }
///
/// // GetSearchSummary runs only if customer is null.
/// WriteLineIfNull(customer, $"Customer not found: {GetSearchSummary()}");
/// </code>
/// </example>
[InterpolatedStringHandler]
public struct NullValueInterpolatedStringHandler<T>
{
    private StringBuilder? _builder;
    private StringBuilder.AppendInterpolatedStringHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="NullValueInterpolatedStringHandler{T}"/> struct.
    /// </summary>
    /// <param name="literalLength">The number of constant characters outside of interpolation expressions
    /// in the interpolated string.</param>
    /// <param name="formattedCount">The number of interpolation expressions in the interpolated string.</param>
    /// <param name="value">The value to test for <see langword="null"/>.</param>
    /// <param name="shouldAppend">When this constructor returns, contains <see langword="true"/>
    /// if <paramref name="value"/> is <see langword="null"/>; otherwise, <see langword="false"/>.</param>
    /// <remarks>
    /// <para>This constructor is intended to be called only by compiler-generated code.
    /// It therefore does not validate its arguments.</para>
    /// </remarks>
    public NullValueInterpolatedStringHandler(
        int literalLength,
        int formattedCount,
        T? value,
        out bool shouldAppend)
    {
        shouldAppend = value is null;
        if (!shouldAppend)
        {
            return;
        }

        var builder = new StringBuilder();
        _handler = new(literalLength, formattedCount, builder);
        _builder = builder;
    }

    /// <summary>
    /// Gets the formatted string and clears the handler.
    /// </summary>
    /// <returns>
    /// <para>The formatted string if the value given to the handler is <see langword="null"/>; otherwise, an empty string.</para>
    /// <para>A second call returns an empty string, because the first call clears the handler.</para>
    /// </returns>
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
    public void AppendFormatted<TValue>(TValue value) => _handler.AppendFormatted(value);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T, string?)"/>
    public void AppendFormatted<TValue>(TValue value, string? format) => _handler.AppendFormatted(value, format);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T, int)"/>
    public void AppendFormatted<TValue>(TValue value, int alignment) => _handler.AppendFormatted(value, alignment);

    /// <inheritdoc cref="StringBuilder.AppendInterpolatedStringHandler.AppendFormatted{T}(T, int, string?)"/>
    public void AppendFormatted<TValue>(TValue value, int alignment, string? format)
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
