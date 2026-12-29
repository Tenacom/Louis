// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
#if NET9_0_OR_GREATER
using System.Reflection;
#endif
using System.Runtime.CompilerServices;
using System.Text;
using JetBrains.Annotations;
using Louis.Diagnostics.Internal;
using Louis.Fluency;
#if NET6_0_OR_GREATER
using Louis.Text;
#endif

namespace Louis.Diagnostics;

// The optional parameters of each method are the file path and the line number that the compiler supplies.
// The overloads of a method differ by the type of a required parameter, so a call that omits the optional ones is not ambiguous.
#pragma warning disable RS0026 // Do not add multiple public overloads with optional parameters

// A handler is a mutable struct, and ToStringAndClear resets it. A method takes the handler by reference,
// as Debug.Assert and StringBuilder.Append do, so that ToStringAndClear resets the handler the compiler built, not a copy.
#pragma warning disable CA1045 // Do not pass types by reference

/// <summary>
/// Provides methods to perform self-checks in library or application code.
/// </summary>
/// <remarks>
/// <para>The message of every exception created by this class names the assembly of the calling method.</para>
/// <para>When the JIT compiler inlines the calling method into its own caller,
/// the message names the assembly of that caller instead.</para>
/// <para>On .NET Framework, the last statement of the calling method may be a call to <c>Fail</c> or <c>FailCritically</c>.
/// The message can then name the assembly of the caller of the calling method instead.</para>
/// <para>When an application is published with native AOT, and the MSBuild property <c>StackTraceSupport</c> is <c>false</c>,
/// the message has <c>&lt;unknown&gt;</c> in place of the name of the assembly.</para>
/// </remarks>
// When a call to a method of this class is the last statement of its caller, the JIT compiler can turn the call into a tail call.
// A tail call removes the frame of the caller, which holds the assembly to name. Two rules prevent it, except on .NET Framework:
//   - A method that only throws has no NoInlining. The JIT compiler makes no tail call to a method that never returns,
//     but it does not find out that a method never returns when the method has NoInlining.
//   - Every other method has AggressiveInlining, so that its caller contains no call to it.
// The coverage collector changes the code of the methods it measures, and the JIT compiler then makes tail calls in spite of the two rules.
// ExcludeFromCodeCoverage keeps the methods named by the rules as they are. It has no Justification, which older frameworks lack.
// Ensure and EnsureNotNull do not have the attribute, because each holds a branch to measure.
[StackTraceHidden]
public static class SelfCheck
{
    private const string UnknownAssemblyName = "<unknown>";

    /// <summary>
    /// Creates and returns an exception telling that an internal self-check has failed.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="filePath">The path of the source file where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <param name="lineNumber">The line number in source where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <returns>
    /// A newly-created instance of <see cref="InternalErrorException"/>.
    /// </returns>
    /// <remarks>
    /// <para>The returned exception will be of type <see cref="InternalErrorException"/>; its
    /// <see cref="Exception.Message">Message</see> property will contain the specified
    /// <paramref name="message"/>, preceded by an indication of the assembly, source file,
    /// and line number of the failed check.</para>
    /// </remarks>
    /// <seealso cref="CriticalFailure"/>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static InternalErrorException Failure(
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new(BuildMessage(message, filePath, lineNumber));

    /// <summary>
    /// Creates and returns a critical exception telling that an internal self-check has failed
    /// and the application should terminate immediately.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="filePath">The path of the source file where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <param name="lineNumber">The line number in source where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <returns>
    /// A newly-created instance of <see cref="CriticalInternalErrorException"/>.
    /// </returns>
    /// <remarks>
    /// <para>The returned exception will be of type <see cref="CriticalInternalErrorException"/>; its
    /// <see cref="Exception.Message">Message</see> property will contain the specified
    /// <paramref name="message"/>, preceded by an indication of the assembly, source file,
    /// and line number of the failed check.</para>
    /// <para>The returned exception is of a type that will be considered a critical error
    /// by the <see cref="ExceptionExtensions.IsCriticalError"/> method;
    /// therefore, assuming critical error checks are implemented correctly, it will not
    /// be caught and will cause the application to terminate immediately.</para>
    /// </remarks>
    /// <seealso cref="Failure"/>
    [ExcludeFromCodeCoverage]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static CriticalInternalErrorException CriticalFailure(
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => new(BuildMessage(message, filePath, lineNumber));

    /// <summary>
    /// Throws an exception telling that an internal self-check has failed.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="filePath">The path of the source file where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <param name="lineNumber">The line number in source where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <remarks>
    /// <para>The thrown exception will be of type <see cref="InternalErrorException"/>; its
    /// <see cref="Exception.Message">Message</see> property will contain the specified
    /// <paramref name="message"/>, preceded by an indication of the assembly, source file,
    /// and line number of the failed check.</para>
    /// </remarks>
    [ExcludeFromCodeCoverage]
    [DoesNotReturn]
    public static void Fail(
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => throw new InternalErrorException(BuildMessage(message, filePath, lineNumber));

    /// <summary>
    /// Throws a critical exception telling that an internal self-check has failed.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="filePath">The path of the source file where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <param name="lineNumber">The line number in source where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <remarks>
    /// <para>The thrown exception will be of type <see cref="CriticalInternalErrorException"/>; its
    /// <see cref="Exception.Message">Message</see> property will contain the specified
    /// <paramref name="message"/>, preceded by an indication of the assembly, source file,
    /// and line number of the failed check.</para>
    /// <para>The thrown exception is of a type that will be considered critical by the <see cref="ExceptionExtensions.IsCriticalError"/>
    /// method; therefore, assuming critical exception checks are implemented correctly, it will not
    /// be caught and will cause the application to terminate immediately.</para>
    /// </remarks>
    [ExcludeFromCodeCoverage]
    [DoesNotReturn]
    public static void FailCritically(
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => throw new CriticalInternalErrorException(BuildMessage(message, filePath, lineNumber));

    /// <summary>
    /// Throws an exception telling that an internal self-check has failed.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="message">The exception message.</param>
    /// <param name="filePath">The path of the source file where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <param name="lineNumber">The line number in source where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <returns>This method never returns.</returns>
    /// <remarks>
    /// <para>The thrown exception will be of type <see cref="InternalErrorException"/>; its
    /// <see cref="Exception.Message">Message</see> property will contain the specified
    /// <paramref name="message"/>, preceded by an indication of the assembly, source file,
    /// and line number of the failed check.</para>
    /// </remarks>
    [ExcludeFromCodeCoverage]
    [DoesNotReturn]
    public static T Fail<T>(
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => throw new InternalErrorException(BuildMessage(message, filePath, lineNumber));

    /// <summary>
    /// Throws a critical exception telling that an internal self-check has failed.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="message">The exception message.</param>
    /// <param name="filePath">The path of the source file where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <param name="lineNumber">The line number in source where this method is called.
    /// This parameter is automatically added by the compiler and should never be provided explicitly.</param>
    /// <returns>This method never returns.</returns>
    /// <remarks>
    /// <para>The thrown exception will be of type <see cref="CriticalInternalErrorException"/>; its
    /// <see cref="Exception.Message">Message</see> property will contain the specified
    /// <paramref name="message"/>, preceded by an indication of the assembly, source file,
    /// and line number of the failed check.</para>
    /// <para>The thrown exception is of a type that will be considered critical by the <see cref="ExceptionExtensions.IsCriticalError"/>
    /// method; therefore, assuming critical exception checks are implemented correctly, it will not
    /// be caught and will cause the application to terminate immediately.</para>
    /// </remarks>
    [ExcludeFromCodeCoverage]
    [DoesNotReturn]
    public static T FailCritically<T>(
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        => throw new CriticalInternalErrorException(BuildMessage(message, filePath, lineNumber));

    /// <summary>
    /// Throws an <see cref="InternalErrorException"/> if a condition is <see langword="false"/>.
    /// </summary>
    /// <param name="condition">
    /// <para>The condition to check.</para>
    /// <para>The compiler takes the condition as <see langword="true"/> after the call.
    /// When the condition is <c>text is not null</c>, the code that follows can use <c>text</c> without a nullable warning.</para>
    /// </param>
    /// <param name="message">
    /// <para>The message of the exception.
    /// The assembly, the source file, and the line of the call precede this message in the exception.</para>
    /// <para>In the <c>netstandard</c> and .NET Framework builds of Louis, an interpolated string is formatted on every call,
    /// even if <paramref name="condition"/> is <see langword="true"/>.</para>
    /// </param>
    /// <param name="filePath">The path of the source file that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <param name="lineNumber">The number of the line that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <exception cref="InternalErrorException"><paramref name="condition"/> is <see langword="false"/>.</exception>
    /// <remarks>
    /// <para>The check runs in every build configuration, including Release.</para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Ensure(
        [DoesNotReturnIf(false)] bool condition,
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
    {
        if (!condition)
        {
            ThrowFailure(message, filePath, lineNumber);
        }
    }

#if NET6_0_OR_GREATER
    /// <summary>
    /// Throws an <see cref="InternalErrorException"/> if a condition is <see langword="false"/>,
    /// with an interpolated string as the message of the exception.
    /// </summary>
    /// <param name="condition">
    /// <para>The condition to check.</para>
    /// <para>The compiler takes the condition as <see langword="true"/> after the call.
    /// When the condition is <c>text is not null</c>, the code that follows can use <c>text</c> without a nullable warning.</para>
    /// </param>
    /// <param name="message">
    /// <para>The interpolated string to use as the message of the exception.
    /// The assembly, the source file, and the line of the call precede this message in the exception.</para>
    /// <para>The expressions inside the interpolated string are evaluated only
    /// if <paramref name="condition"/> is <see langword="false"/>.</para>
    /// </param>
    /// <param name="filePath">The path of the source file that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <param name="lineNumber">The number of the line that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <exception cref="InternalErrorException"><paramref name="condition"/> is <see langword="false"/>.</exception>
    /// <remarks>
    /// <para>The check runs in every build configuration, including Release.</para>
    /// <para>This method is not available in the <c>netstandard</c> and .NET Framework builds of Louis,
    /// because their BCL has no <see cref="StringBuilder.AppendInterpolatedStringHandler"/>.</para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void Ensure(
        [DoesNotReturnIf(false)] bool condition,
        [InterpolatedStringHandlerArgument(nameof(condition))] ref FalseConditionInterpolatedStringHandler message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
    {
        if (!condition)
        {
            ThrowFailure(message.ToStringAndClear(), filePath, lineNumber);
        }
    }
#endif

    /// <summary>
    /// Throws an <see cref="InternalErrorException"/> if a value is <see langword="null"/>,
    /// and returns the value otherwise.
    /// </summary>
    /// <typeparam name="T">The type of <paramref name="value"/>.</typeparam>
    /// <param name="value">
    /// <para>The value to check.</para>
    /// <para>The compiler takes the argument as not <see langword="null"/> after the call.</para>
    /// </param>
    /// <param name="message">
    /// <para>The message of the exception.
    /// The assembly, the source file, and the line of the call precede this message in the exception.</para>
    /// <para>In the <c>netstandard</c> and .NET Framework builds of Louis, an interpolated string is formatted on every call,
    /// even if <paramref name="value"/> is not <see langword="null"/>.</para>
    /// </param>
    /// <param name="filePath">The path of the source file that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <param name="lineNumber">The number of the line that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <returns>The value of <paramref name="value"/>, which is not <see langword="null"/>.</returns>
    /// <exception cref="InternalErrorException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T EnsureNotNull<T>(
        [ValidatedNotNull, NotNull, NoEnumeration] T? value,
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
    {
        if (value is null)
        {
            ThrowFailure(message, filePath, lineNumber);
        }

        return value;
    }

    /// <summary>
    /// Throws an <see cref="InternalErrorException"/> if a value of a nullable value type is <see langword="null"/>,
    /// and returns the underlying value otherwise.
    /// </summary>
    /// <typeparam name="T">The underlying value type of <paramref name="value"/>.</typeparam>
    /// <param name="value">
    /// <para>The value to check.</para>
    /// <para>The compiler takes the argument as not <see langword="null"/> after the call.</para>
    /// </param>
    /// <param name="message">
    /// <para>The message of the exception.
    /// The assembly, the source file, and the line of the call precede this message in the exception.</para>
    /// <para>In the <c>netstandard</c> and .NET Framework builds of Louis, an interpolated string is formatted on every call,
    /// even if <paramref name="value"/> is not <see langword="null"/>.</para>
    /// </param>
    /// <param name="filePath">The path of the source file that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <param name="lineNumber">The number of the line that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <returns>The underlying value of <paramref name="value"/>.</returns>
    /// <exception cref="InternalErrorException"><paramref name="value"/> is <see langword="null"/>.</exception>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T EnsureNotNull<T>(
        [ValidatedNotNull, NotNull] T? value,
        string message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        where T : struct
    {
        if (!value.HasValue)
        {
            ThrowFailure(message, filePath, lineNumber);
        }

        return value.GetValueOrDefault();
    }

#if NET6_0_OR_GREATER
    /// <summary>
    /// Throws an <see cref="InternalErrorException"/> if a value is <see langword="null"/>,
    /// with an interpolated string as the message of the exception. Otherwise, returns the value.
    /// </summary>
    /// <typeparam name="T">The type of <paramref name="value"/>.</typeparam>
    /// <param name="value">
    /// <para>The value to check.</para>
    /// <para>The compiler takes the argument as not <see langword="null"/> after the call.</para>
    /// </param>
    /// <param name="message">
    /// <para>The interpolated string to use as the message of the exception.
    /// The assembly, the source file, and the line of the call precede this message in the exception.</para>
    /// <para>The expressions inside the interpolated string are evaluated only
    /// if <paramref name="value"/> is <see langword="null"/>.</para>
    /// </param>
    /// <param name="filePath">The path of the source file that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <param name="lineNumber">The number of the line that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <returns>The value of <paramref name="value"/>, which is not <see langword="null"/>.</returns>
    /// <exception cref="InternalErrorException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// <para>This method is not available in the <c>netstandard</c> and .NET Framework builds of Louis,
    /// because their BCL has no <see cref="StringBuilder.AppendInterpolatedStringHandler"/>.</para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T EnsureNotNull<T>(
        [ValidatedNotNull, NotNull, NoEnumeration] T? value,
        [InterpolatedStringHandlerArgument(nameof(value))] ref NullValueInterpolatedStringHandler<T> message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
    {
        if (value is null)
        {
            ThrowFailure(message.ToStringAndClear(), filePath, lineNumber);
        }

        return value;
    }

    /// <summary>
    /// Throws an <see cref="InternalErrorException"/> if a value of a nullable value type is <see langword="null"/>,
    /// with an interpolated string as the message of the exception. Otherwise, returns the underlying value.
    /// </summary>
    /// <typeparam name="T">The underlying value type of <paramref name="value"/>.</typeparam>
    /// <param name="value">
    /// <para>The value to check.</para>
    /// <para>The compiler takes the argument as not <see langword="null"/> after the call.</para>
    /// </param>
    /// <param name="message">
    /// <para>The interpolated string to use as the message of the exception.
    /// The assembly, the source file, and the line of the call precede this message in the exception.</para>
    /// <para>The expressions inside the interpolated string are evaluated only
    /// if <paramref name="value"/> is <see langword="null"/>.</para>
    /// </param>
    /// <param name="filePath">The path of the source file that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <param name="lineNumber">The number of the line that contains the call.
    /// The compiler supplies this argument. Do not pass it explicitly.</param>
    /// <returns>The underlying value of <paramref name="value"/>.</returns>
    /// <exception cref="InternalErrorException"><paramref name="value"/> is <see langword="null"/>.</exception>
    /// <remarks>
    /// <para>This method is not available in the <c>netstandard</c> and .NET Framework builds of Louis,
    /// because their BCL has no <see cref="StringBuilder.AppendInterpolatedStringHandler"/>.</para>
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static T EnsureNotNull<T>(
        [ValidatedNotNull, NotNull] T? value,
        [InterpolatedStringHandlerArgument(nameof(value))] ref NullValueInterpolatedStringHandler<T?> message,
        [CallerFilePath] string filePath = "",
        [CallerLineNumber] int lineNumber = 0)
        where T : struct
    {
        if (!value.HasValue)
        {
            ThrowFailure(message.ToStringAndClear(), filePath, lineNumber);
        }

        return value.GetValueOrDefault();
    }
#endif

    [ExcludeFromCodeCoverage]
    [DoesNotReturn]
    private static void ThrowFailure(string message, string filePath, int lineNumber)
        => throw new InternalErrorException(BuildMessage(message, filePath, lineNumber));

    private static string BuildMessage(string message, string filePath, int lineNumber)
    {
        // No point in throwing an exception if message is null.
        // ReSharper complains because message should never be null, but not guarding against null would trigger CA1062.
        // ReSharper disable once NullCoalescingConditionIsAlwaysNotNullAccordingToAPIContract
        message ??= "<no message>";

        var assemblyName = GetCallingAssemblyName();

        // Ignore the line number if there is no source file to refer to.
        var haveFilePath = !string.IsNullOrEmpty(filePath);
        if (!haveFilePath)
        {
            lineNumber = 0;
        }

        // Precompute StringBuilder capacity to avoid multiple allocations:
        //   - message length, plus
        //   - assembly name length, plus
        //   - 3 chars for "[" and "] ", plus
        //   - if filePath is specified, file path length + 2 chars for ": " + 12 chars for "(<line number>)"
        //     (assuming 10 digits for lineNumber, as that's the maximum number of digits for a positive 32-bit integer)
        var capacity = message.Length + assemblyName.Length + 3 + (haveFilePath ? filePath.Length + 14 : 0);
        return new StringBuilder(capacity)
            .Append('[')
            .Append(assemblyName)
            .If(haveFilePath, x => x
                .Append(": ")
                .Append(filePath)
                .If(lineNumber > 0, y => y
                    .Append('(')
                    .Append(lineNumber)
                    .Append(')')))
            .Append("] ")
            .Append(message)
            .ToString();
    }

    // The JIT compiler inlines some methods of this class, so the number of frames above the caller is not fixed.
    private static string GetCallingAssemblyName()
    {
        var frames = new StackTrace(fNeedFileInfo: false).GetFrames();
#if !NETCOREAPP3_0_OR_GREATER
        if (frames is null)
        {
            return UnknownAssemblyName;
        }
#endif

        return frames.Select(GetAssemblyName).FirstOrDefault(static x => x is not null) ?? UnknownAssemblyName;

        // Returns null for a frame of SelfCheck, so that the search goes on with the next frame.
        static string? GetAssemblyName(StackFrame frame)
        {
#if NET9_0_OR_GREATER
            // StackFrame.GetMethod returns null in a native AOT application.
            var method = DiagnosticMethodInfo.Create(frame);
            return method is null ? UnknownAssemblyName
                : method.DeclaringTypeName == typeof(SelfCheck).FullName ? null
                : new AssemblyName(method.DeclaringAssemblyName).Name ?? UnknownAssemblyName;
#else
            var method = frame.GetMethod();
            return method is null ? UnknownAssemblyName
                : method.DeclaringType == typeof(SelfCheck) ? null
                : method.Module.Assembly.GetName().Name ?? UnknownAssemblyName;
#endif
        }
    }
}
