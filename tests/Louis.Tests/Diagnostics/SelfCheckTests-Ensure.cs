// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Louis.Diagnostics;

// ReSharper disable ExplicitCallerInfoArgument // the tests pass the file path and the line number on purpose, to pin the message format

// The coverage collector changes the code of Ensure, and the JIT compiler can then turn a call to it into a tail call.
// A tail call removes the frame of the caller, which the message names. Each caller of a check that fails has NoOptimization to keep it.
partial class SelfCheckTests
{
    [Test]
    public async Task Ensure_WithTrue_DoesNotThrow()
    {
        await Assert.That(() => SelfCheck.Ensure(true, "Something failed.")).ThrowsNothing();
    }

    [Test]
    public async Task Ensure_WithFalse_ThrowsInternalErrorExceptionWithMessage()
    {
        [MethodImpl(MethodImplOptions.NoOptimization)]
        static void Act() => SelfCheck.Ensure(false, "Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task Ensure_WithCompilerSuppliedArguments_NamesCallingFileAndLine()
    {
        var line = CurrentLine() + 3;

        [MethodImpl(MethodImplOptions.NoOptimization)]
        static void Act() => SelfCheck.Ensure(false, "Something failed.");

        var expected = $"[{await GetAssemblyName()}: {CurrentFile()}({line.ToString(CultureInfo.InvariantCulture)})] Something failed.";

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo(expected);
    }

    [Test]
    public async Task Ensure_WithFalseAndInterpolatedMessage_ThrowsWithFormattedMessage()
    {
        var calls = 0;

        [MethodImpl(MethodImplOptions.NoOptimization)]
        void Act() => SelfCheck.Ensure(false, $"Call {++calls} failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Call 1 failed.");
        await Assert.That(calls).IsEqualTo(1);
    }

#if NET6_0_OR_GREATER
    [Test]
    public async Task Ensure_WithTrueAndInterpolatedMessage_DoesNotFormatMessage()
    {
        var calls = 0;

        SelfCheck.Ensure(true, $"Call {++calls} failed.");

        await Assert.That(calls).IsEqualTo(0);
    }
#endif

    [Test]
    public async Task Ensure_WithConstantMessage_BindsToStringOverload()
    {
        Expression<Action> call = () => SelfCheck.Ensure(true, $"{nameof(SelfCheck)} failed.", "Foo.cs", 42);

        await Assert.That(GetMessageType(call)).IsEqualTo(typeof(string));
    }

    // This test verifies at compile time that the compiler takes the condition as true after the call.
    [Test]
    public async Task Ensure_WithNullTest_LetsCallerDereferenceValue()
    {
        static int GetLength(string? text)
        {
            SelfCheck.Ensure(text is not null, "The text is null.");
            return text.Length;
        }

        await Assert.That(GetLength("abc")).IsEqualTo(3);
    }
}

// ReSharper restore ExplicitCallerInfoArgument
