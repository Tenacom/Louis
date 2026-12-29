// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
#if NET9_0_OR_GREATER
using System.Reflection;
#endif
using System.Runtime.CompilerServices;
using System.Text;
using Louis.Fluency;

namespace Louis.Diagnostics;

/// <summary>
/// Provides methods to perform self-checks in library or application code.
/// </summary>
/// <remarks>
/// <para>The message of every exception created by this class names the assembly of the calling method.</para>
/// <para>When the JIT compiler inlines the calling method into its own caller,
/// the message names the assembly of that caller instead.</para>
/// <para>On .NET Framework, the last statement of the calling method may be a call to a method of this class that throws.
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
        foreach (var frame in new StackTrace(fNeedFileInfo: false).GetFrames())
        {
#if NET9_0_OR_GREATER
            // StackFrame.GetMethod returns null in a native AOT application.
            var method = DiagnosticMethodInfo.Create(frame);
            if (method is null)
            {
                break;
            }

            if (method.DeclaringTypeName != typeof(SelfCheck).FullName)
            {
                return new AssemblyName(method.DeclaringAssemblyName).Name ?? UnknownAssemblyName;
            }
#else
            var method = frame.GetMethod();
            if (method is null)
            {
                break;
            }

            if (method.DeclaringType != typeof(SelfCheck))
            {
                return method.Module.Assembly.GetName().Name ?? UnknownAssemblyName;
            }
#endif
        }

        return UnknownAssemblyName;
    }
}
