// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Louis.Diagnostics;

// ReSharper disable ExplicitCallerInfoArgument // the tests pass the file path and the line number on purpose, to pin the message format

// The coverage collector changes the code of EnsureNotNull, and the JIT compiler can then turn a call to it into a tail call.
// A tail call removes the frame of the caller, which the message names. Each caller of a check that fails has NoOptimization to keep it.
partial class SelfCheckTests
{
    [Test]
    public async Task EnsureNotNull_WithReference_ReturnsSameReference()
    {
        var value = new object();

        await Assert.That(SelfCheck.EnsureNotNull(value, "Something failed.")).IsSameReferenceAs(value);
    }

    [Test]
    public async Task EnsureNotNull_WithNullableValue_ReturnsUnderlyingValue()
    {
        int? value = 0;

        // The declared type verifies at compile time that the method returns the underlying type.
        int result = SelfCheck.EnsureNotNull(value, "Something failed.");

        await Assert.That(result).IsEqualTo(0);
    }

    [Test]
    public async Task EnsureNotNull_WithNullReference_ThrowsInternalErrorExceptionWithMessage()
    {
        [MethodImpl(MethodImplOptions.NoOptimization)]
        static void Act() => _ = SelfCheck.EnsureNotNull((string?)null, "Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task EnsureNotNull_WithNullNullableValue_ThrowsInternalErrorExceptionWithMessage()
    {
        [MethodImpl(MethodImplOptions.NoOptimization)]
        static void Act() => _ = SelfCheck.EnsureNotNull((int?)null, "Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task EnsureNotNull_WithCompilerSuppliedArguments_NamesCallingFileAndLine()
    {
        var line = CurrentLine() + 3;

        [MethodImpl(MethodImplOptions.NoOptimization)]
        static void Act() => _ = SelfCheck.EnsureNotNull((string?)null, "Something failed.");

        var expected = $"[{await GetAssemblyName()}: {CurrentFile()}({line.ToString(CultureInfo.InvariantCulture)})] Something failed.";

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo(expected);
    }

    [Test]
    public async Task EnsureNotNull_WithNullReferenceAndInterpolatedMessage_ThrowsWithFormattedMessage()
    {
        var calls = 0;

        [MethodImpl(MethodImplOptions.NoOptimization)]
        void Act() => _ = SelfCheck.EnsureNotNull((string?)null, $"Call {++calls} failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Call 1 failed.");
        await Assert.That(calls).IsEqualTo(1);
    }

    [Test]
    public async Task EnsureNotNull_WithNullNullableValueAndInterpolatedMessage_ThrowsWithFormattedMessage()
    {
        var calls = 0;

        [MethodImpl(MethodImplOptions.NoOptimization)]
        void Act() => _ = SelfCheck.EnsureNotNull((int?)null, $"Call {++calls} failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Call 1 failed.");
        await Assert.That(calls).IsEqualTo(1);
    }

#if NET6_0_OR_GREATER
    [Test]
    public async Task EnsureNotNull_WithReferenceAndInterpolatedMessage_DoesNotFormatMessage()
    {
        var calls = 0;
        var value = new object();

        var result = SelfCheck.EnsureNotNull(value, $"Call {++calls} failed.");

        await Assert.That(result).IsSameReferenceAs(value);
        await Assert.That(calls).IsEqualTo(0);
    }

    [Test]
    public async Task EnsureNotNull_WithNullableValueAndInterpolatedMessage_DoesNotFormatMessage()
    {
        var calls = 0;
        int? value = 0;

        // The declared type verifies at compile time that the method returns the underlying type.
        int result = SelfCheck.EnsureNotNull(value, $"Call {++calls} failed.");

        await Assert.That(result).IsEqualTo(0);
        await Assert.That(calls).IsEqualTo(0);
    }
#endif

    [Test]
    public async Task EnsureNotNull_WithConstantMessage_BindsToStringOverload()
    {
        Expression<Func<string>> referenceCall = () => SelfCheck.EnsureNotNull("abc", $"{nameof(SelfCheck)} failed.", "Foo.cs", 42);
        Expression<Func<int>> valueCall = () => SelfCheck.EnsureNotNull((int?)0, $"{nameof(SelfCheck)} failed.", "Foo.cs", 42);

        await Assert.That(GetMessageType(referenceCall)).IsEqualTo(typeof(string));
        await Assert.That(GetMessageType(valueCall)).IsEqualTo(typeof(string));
    }

    // This test verifies at compile time that the compiler takes the result as not null.
    [Test]
    public async Task EnsureNotNull_LetsCallerDereferenceResult()
    {
        static int GetLength(string? text) => SelfCheck.EnsureNotNull(text, "The text is null.").Length;

        await Assert.That(GetLength("abc")).IsEqualTo(3);
    }

    // This test verifies at compile time that the compiler takes the argument as not null after the call.
    [Test]
    public async Task EnsureNotNull_LetsCallerDereferenceArgument()
    {
        static int GetLength(string? text)
        {
            _ = SelfCheck.EnsureNotNull(text, "The text is null.");
            return text.Length;
        }

        await Assert.That(GetLength("abc")).IsEqualTo(3);
    }
}

// ReSharper restore ExplicitCallerInfoArgument
