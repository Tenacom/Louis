// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER

using System.Runtime.CompilerServices;
using Louis.Text;

internal sealed class NullValueInterpolatedStringHandlerTests
{
    [Test]
    public async Task Constructor_WithNullReference_EnablesFormatting()
    {
        await Assert.That(FormatIfNull<string>(null, $"a{1}b")).IsEqualTo("a1b");
    }

    [Test]
    public async Task Constructor_WithReference_DisablesFormatting()
    {
        await Assert.That(FormatIfNull(string.Empty, $"a{1}b")).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task Constructor_WithNullNullableValue_EnablesFormatting()
    {
        await Assert.That(FormatIfNull<int?>(null, $"a{1}b")).IsEqualTo("a1b");
    }

    [Test]
    public async Task Constructor_WithNullableValue_DisablesFormatting()
    {
        await Assert.That(FormatIfNull<int?>(0, $"a{1}b")).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task Constructor_WithNonNullableValue_DisablesFormatting()
    {
        await Assert.That(FormatIfNull(0, $"a{1}b")).IsEqualTo(string.Empty);
    }

    [Test]
    public async Task Constructor_WithNull_EvaluatesHoles()
    {
        var calls = 0;
        int Next() => ++calls;

        _ = FormatIfNull<string>(null, $"{Next()}");

        await Assert.That(calls).IsEqualTo(1);
    }

    [Test]
    public async Task Constructor_WithValue_SkipsHoles()
    {
        var calls = 0;
        int Next() => ++calls;

        _ = FormatIfNull("x", $"{Next()}");

        await Assert.That(calls).IsEqualTo(0);
    }

    [Test]
    public async Task AppendLiteral_AppendsText()
    {
        await Assert.That(FormatIfNull<string>(null, $"abc")).IsEqualTo("abc");
    }

    [Test]
    public async Task AppendFormatted_WithValue_AppendsValue()
    {
        await Assert.That(FormatIfNull<string>(null, $"{42}")).IsEqualTo("42");
    }

    [Test]
    public async Task AppendFormatted_WithValueAndFormat_AppendsFormattedValue()
    {
        await Assert.That(FormatIfNull<string>(null, $"{42:X}")).IsEqualTo("2A");
    }

    [Test]
    public async Task AppendFormatted_WithValueAndAlignment_AppendsAlignedValue()
    {
        await Assert.That(FormatIfNull<string>(null, $"{42,4}")).IsEqualTo("  42");
    }

    [Test]
    public async Task AppendFormatted_WithValueAlignmentAndFormat_AppendsAlignedFormattedValue()
    {
        await Assert.That(FormatIfNull<string>(null, $"{42,4:X}")).IsEqualTo("  2A");
    }

    [Test]
    public async Task AppendFormatted_WithSpan_AppendsSpan()
    {
        await Assert.That(FormatIfNull<string>(null, $"{"abc".AsSpan()}")).IsEqualTo("abc");
    }

    [Test]
    public async Task AppendFormatted_WithSpanAndAlignment_AppendsAlignedSpan()
    {
        await Assert.That(FormatIfNull<string>(null, $"{"abc".AsSpan(),5}")).IsEqualTo("  abc");
    }

    [Test]
    public async Task AppendFormatted_WithString_AppendsString()
    {
        // ReSharper disable once StringLiteralAsInterpolationArgument // a string in a hole is the case under test
        await Assert.That(FormatIfNull<string>(null, $"{"abc"}")).IsEqualTo("abc");
    }

    // A string hole with an alignment and no format binds to the generic overload, because the compiler
    // prefers a method whose parameters all have an argument, as it does with StringBuilder.AppendInterpolatedStringHandler.
    [Test]
    public async Task AppendFormatted_WithStringAlignmentAndFormat_AppendsAlignedString()
    {
        await Assert.That(FormatIfNull<string>(null, $"{"abc",-5:x}")).IsEqualTo("abc  ");
    }

    [Test]
    public async Task AppendFormatted_WithObjectAlignmentAndFormat_AppendsAlignedFormattedObject()
    {
        await Assert.That(FormatIfNull<string>(null, $"{(object)42,4:X}")).IsEqualTo("  2A");
    }

    [Test]
    public async Task ToStringAndClear_OnSecondCall_ReturnsEmptyString()
    {
        var (first, second) = FormatTwiceIfNull<string>(null, $"a{1}b");

        await Assert.That(first).IsEqualTo("a1b");
        await Assert.That(second).IsEqualTo(string.Empty);
    }

    // ReSharper disable once EntityNameCapturedOnly.Local // InterpolatedStringHandlerArgument passes value to the handler
    private static string FormatIfNull<T>(
        T? value,
        [InterpolatedStringHandlerArgument(nameof(value))] ref NullValueInterpolatedStringHandler<T> message)
        => message.ToStringAndClear();

    // ReSharper disable once EntityNameCapturedOnly.Local // InterpolatedStringHandlerArgument passes value to the handler
    private static (string First, string Second) FormatTwiceIfNull<T>(
        T? value,
        [InterpolatedStringHandlerArgument(nameof(value))] ref NullValueInterpolatedStringHandler<T> message)
        => (message.ToStringAndClear(), message.ToStringAndClear());
}

#endif
