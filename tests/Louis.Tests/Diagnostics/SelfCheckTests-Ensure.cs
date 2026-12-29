// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Linq.Expressions;
#if !NETFRAMEWORK
using System.Runtime.CompilerServices;
#endif
using Louis.Diagnostics;

// ReSharper disable ExplicitCallerInfoArgument // the tests pass the file path and the line number on purpose, to pin the message format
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
        static void Act() => SelfCheck.Ensure(false, "Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task Ensure_WithCompilerSuppliedArguments_NamesCallingFileAndLine()
    {
        var line = CurrentLine() + 2;

        static void Act() => SelfCheck.Ensure(false, "Something failed.");

        var expected = $"[{await GetAssemblyName()}: {CurrentFile()}({line.ToString(CultureInfo.InvariantCulture)})] Something failed.";

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo(expected);
    }

    [Test]
    public async Task Ensure_AsLastCallOfOptimizedCaller_NamesAssemblyOfCaller()
    {
        // TUnit calls the local function, so a message that skips the frame of the function names an assembly of TUnit.
        // The function has AggressiveOptimization because .NET otherwise compiles it without tail calls at first.
#if !NETFRAMEWORK
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
        static void Act() => SelfCheck.Ensure(false, "Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task Ensure_WithFalseAndInterpolatedMessage_ThrowsWithFormattedMessage()
    {
        var calls = 0;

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
