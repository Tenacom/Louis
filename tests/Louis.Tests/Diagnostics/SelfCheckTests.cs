// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Louis.Diagnostics;

// ReSharper disable ExplicitCallerInfoArgument // the tests pass the file path and the line number on purpose, to pin the message format
internal sealed partial class SelfCheckTests
{
    [Test]
    public async Task Failure_ReturnsInternalErrorExceptionWithMessage()
    {
        var exception = SelfCheck.Failure("Something failed.", "Foo.cs", 42);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task CriticalFailure_ReturnsCriticalInternalErrorExceptionWithMessage()
    {
        var exception = SelfCheck.CriticalFailure("Something failed.", "Foo.cs", 42);

        await Assert.That(exception).IsTypeOf<CriticalInternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task Fail_ThrowsInternalErrorExceptionWithMessage()
    {
        static void Act() => SelfCheck.Fail("Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task FailCritically_ThrowsCriticalInternalErrorExceptionWithMessage()
    {
        static void Act() => SelfCheck.FailCritically("Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<CriticalInternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<CriticalInternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task FailOfT_ThrowsInternalErrorExceptionWithMessage()
    {
        static void Act() => SelfCheck.Fail<int>("Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<InternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task FailCriticallyOfT_ThrowsCriticalInternalErrorExceptionWithMessage()
    {
        static void Act() => SelfCheck.FailCritically<int>("Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<CriticalInternalErrorException>(Act);

        await Assert.That(exception).IsTypeOf<CriticalInternalErrorException>();
        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task Failure_WithCompilerSuppliedArguments_NamesCallingFileAndLine()
    {
        var (exception, line) = (SelfCheck.Failure("Something failed."), CurrentLine());
        var expected = $"[{await GetAssemblyName()}: {CurrentFile()}({line.ToString(CultureInfo.InvariantCulture)})] Something failed.";

        await Assert.That(exception.Message).IsEqualTo(expected);
    }

    [Test]
    public async Task Failure_AsLastCallOfOptimizedCaller_NamesAssemblyOfCaller()
    {
        // Lazy<T> calls the local function, so a message that skips the frame of the function names an assembly of the BCL.
        // The function has AggressiveOptimization because .NET otherwise compiles it without tail calls at first.
#if !NETFRAMEWORK
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
        static InternalErrorException Act() => SelfCheck.Failure("Something failed.", "Foo.cs", 42);

        var exception = new Lazy<InternalErrorException>(Act).Value;

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task CriticalFailure_AsLastCallOfOptimizedCaller_NamesAssemblyOfCaller()
    {
        // Lazy<T> calls the local function, so a message that skips the frame of the function names an assembly of the BCL.
        // The function has AggressiveOptimization because .NET otherwise compiles it without tail calls at first.
#if !NETFRAMEWORK
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
        static CriticalInternalErrorException Act() => SelfCheck.CriticalFailure("Something failed.", "Foo.cs", 42);

        var exception = new Lazy<CriticalInternalErrorException>(Act).Value;

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task Fail_AsLastCallOfOptimizedCaller_NamesAssemblyOfCaller()
    {
        // TUnit calls the local function, so a message that skips the frame of the function names an assembly of TUnit.
        // The function has AggressiveOptimization because .NET otherwise compiles it without tail calls at first.
#if !NETFRAMEWORK
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
        static void Act() => SelfCheck.Fail("Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<InternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    [Test]
    public async Task FailCritically_AsLastCallOfOptimizedCaller_NamesAssemblyOfCaller()
    {
        // TUnit calls the local function, so a message that skips the frame of the function names an assembly of TUnit.
        // The function has AggressiveOptimization because .NET otherwise compiles it without tail calls at first.
#if !NETFRAMEWORK
        [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
        static void Act() => SelfCheck.FailCritically("Something failed.", "Foo.cs", 42);

        var exception = Assert.Throws<CriticalInternalErrorException>(Act);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] Something failed.");
    }

    // The runtime makes no tail call to a method with the flag RequireSecObject, and does not inline the caller of the method.
    // The frame of the caller, which the message names, then stays on the stack.
    [Test]
    public async Task EveryPublicMethod_HasRequireSecObject()
    {
        var methods = typeof(SelfCheck)
            .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(static x => !x.Attributes.HasFlag(MethodAttributes.RequireSecObject));

        await Assert.That(methods).IsEmpty();
    }

    [Test]
    public async Task Failure_WithEmptyFilePath_OmitsFileAndLine()
    {
        var exception = SelfCheck.Failure("Something failed.", string.Empty, 42);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}] Something failed.");
    }

    [Test]
    public async Task Failure_WithZeroLineNumber_OmitsLine()
    {
        var exception = SelfCheck.Failure("Something failed.", "Foo.cs", 0);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs] Something failed.");
    }

    [Test]
    public async Task Failure_WithNullMessage_UsesPlaceholder()
    {
        // ! Null on purpose: testing null detection
        var exception = SelfCheck.Failure(null!, "Foo.cs", 42);

        await Assert.That(exception.Message).IsEqualTo($"[{await GetAssemblyName()}: Foo.cs(42)] <no message>");
    }

    private static async Task<string> GetAssemblyName()
        => await Assert.That(typeof(SelfCheckTests).Assembly.GetName().Name).IsNotNull();

    private static string CurrentFile([CallerFilePath] string filePath = "") => filePath;

    private static int CurrentLine([CallerLineNumber] int lineNumber = 0) => lineNumber;

    // Returns the type of the message parameter of the overload that the compiler chose for a call.
    private static Type GetMessageType(LambdaExpression call)
        => call.Body is MethodCallExpression { Method: var method }
            ? method.GetParameters().Single(static x => x.Name == "message").ParameterType
            : throw new InvalidOperationException("The expression is not a method call.");
}

// ReSharper restore ExplicitCallerInfoArgument
