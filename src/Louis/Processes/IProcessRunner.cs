// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET8_0_OR_GREATER

using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Louis.Processes;

/// <summary>
/// <para>Runs a child process, waits for it to exit, and returns its outcome.</para>
/// <para>This type is not available in the <c>netstandard</c> and .NET Framework builds of <c>Louis</c>,
/// as <see cref="ProcessRunner"/> is not.</para>
/// </summary>
/// <seealso cref="ProcessRunner"/>
public interface IProcessRunner
{
    /// <summary>
    /// Asynchronously runs a child process and waits for it to exit.
    /// </summary>
    /// <param name="executable">The name or the path of the program to run.</param>
    /// <param name="arguments">The arguments of the program.
    /// Each item reaches the program as one argument, whatever characters it holds.</param>
    /// <param name="options">The options of the run, or <see langword="null"/> to use the default value of every option.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken"/> that, when signaled, ends the run.
    /// See the "Remarks" section for more details.</param>
    /// <returns>A <see cref="Task{TResult}"/> whose result describes the outcome of the run.</returns>
    /// <exception cref="ArgumentNullException">
    /// <para><paramref name="executable"/> is <see langword="null"/>.</para>
    /// <para>- or -</para>
    /// <para><paramref name="arguments"/> is <see langword="null"/>.</para>
    /// </exception>
    /// <exception cref="ArgumentException"><paramref name="arguments"/> holds a <see langword="null"/> item.</exception>
    /// <exception cref="System.ComponentModel.Win32Exception">The program could not be started.
    /// For example, <paramref name="executable"/> names a program that does not exist.</exception>
    /// <exception cref="ProcessFailedException">The process exited with a code other than 0,
    /// and <see cref="ProcessRunOptions.ThrowOnNonZeroExitCode"/> is <see langword="true"/>.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was signaled
    /// before the run ended.</exception>
    /// <remarks>
    /// <para>If the child process is still running when <paramref name="cancellationToken"/> is signaled,
    /// the child is killed, along with the processes it started.</para>
    /// <para>The kill has the limits of <see cref="System.Diagnostics.Process.Kill(bool)"/>.
    /// For example, a process that the current user is not allowed to kill keeps running.</para>
    /// <para>The run does not wait for a process that keeps running.
    /// It ends with the same <see cref="OperationCanceledException"/> as when every process was killed.
    /// Do not take the exception as proof that no process is still running.</para>
    /// </remarks>
    Task<ProcessResult> RunAsync(
        string executable,
        IEnumerable<string> arguments,
        ProcessRunOptions? options = null,
        CancellationToken cancellationToken = default);
}

#endif
