// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET8_0_OR_GREATER

using System.Diagnostics;
using System.Globalization;
using System.Text;
using Louis.Processes;
using TUnit.Core.Enums;

// Each test runs ProcessRunner in a process with a console of its own.
// The console of the test host may be the terminal of the user, and the other tests use it at the same time.
[RunOn(OS.Windows)]
[Timeout(60_000)]
internal sealed class ProcessRunnerConsoleTests
{
    private static readonly string NewLine = Environment.NewLine;

    // At least two of these code pages differ from the one that a new console starts with.
    [Test]
    [Arguments(1252)]
    [Arguments(28591)]
    [Arguments(65001)]
    public async Task RunAsync_WithConsole_SharesItWithChild(int codePage, CancellationToken cancellationToken)
    {
        string[] instructions = [SetCodePage(codePage), "run", ChildProcess.Executable, .. ChildProcess.Arguments("console")];

        var output = await RunInNewConsoleAsync(instructions, cancellationToken);

        await Assert.That(output).IsEqualTo(string.Create(CultureInfo.InvariantCulture, $"{codePage} no window{NewLine}"));
    }

    [Test]
    [Arguments(1252)]
    [Arguments(28591)]
    [Arguments(65001)]
    public async Task RunAsync_WithConsole_DecodesOutputOfNativeChild(int codePage, CancellationToken cancellationToken)
    {
        // cmd writes to a pipe with the code page of its console.
        string[] instructions = [SetCodePage(codePage), "run", "cmd.exe", "/c", "echo perché"];

        var output = await RunInNewConsoleAsync(instructions, cancellationToken);

        await Assert.That(output).IsEqualTo($"perché{NewLine}");
    }

    [Test]
    [Arguments(1252)]
    [Arguments(28591)]
    [Arguments(65001)]
    public async Task RunAsync_WithConsole_DecodesOutputOfDotNetChild(int codePage, CancellationToken cancellationToken)
    {
        string[] instructions = [SetCodePage(codePage), "run", ChildProcess.Executable, .. ChildProcess.Arguments("out:perché")];

        var output = await RunInNewConsoleAsync(instructions, cancellationToken);

        await Assert.That(output).IsEqualTo($"perché{NewLine}");
    }

    [Test]
    public async Task RunAsync_WithConsoleAndOutputEncoding_DecodesOutputWithOutputEncoding(CancellationToken cancellationToken)
    {
        // 1200 is the code page of UTF-16, which no console has.
        string[] instructions = [SetCodePage(65001), "run:1200", ChildProcess.Executable, .. ChildProcess.Arguments("utf16:perché")];

        var output = await RunInNewConsoleAsync(instructions, cancellationToken);

        await Assert.That(output).IsEqualTo($"perché{NewLine}");
    }

    [Test]
    public async Task RunAsync_WithoutConsole_GivesChildNewConsoleWithNoWindow(CancellationToken cancellationToken)
    {
        string[] instructions = ["detach", "run", ChildProcess.Executable, .. ChildProcess.Arguments("console")];

        var output = await RunInNewConsoleAsync(instructions, cancellationToken);

        var codePage = ConsoleUtility.SystemDefaultEncoding.CodePage;
        await Assert.That(output).IsEqualTo(string.Create(CultureInfo.InvariantCulture, $"{codePage} no window{NewLine}"));
    }

    [Test]
    public async Task RunAsync_WithoutConsole_DecodesOutputOfChild(CancellationToken cancellationToken)
    {
        var output = await RunInNewConsoleAsync(["detach", "run", "cmd.exe", "/c", "echo perché"], cancellationToken);

        await Assert.That(output).IsEqualTo($"perché{NewLine}");
    }

    private static string SetCodePage(int codePage) => string.Create(CultureInfo.InvariantCulture, $"codepage:{codePage}");

    // Runs Louis.Tests.ChildProcess with CreateNoWindow on, which gives it a new console with no window.
    // Returns its standard output, which the "run" instruction writes as UTF-16.
    private static async Task<string> RunInNewConsoleAsync(string[] instructions, CancellationToken cancellationToken)
    {
        using var process = new Process();
        process.StartInfo = new ProcessStartInfo(ChildProcess.Executable, ChildProcess.Arguments(instructions))
        {
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            StandardOutputEncoding = Encoding.Unicode,
        };
        _ = process.Start();
        try
        {
            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            await Assert.That(process.ExitCode).IsEqualTo(0);
            return output;
        }
        catch (OperationCanceledException)
        {
            process.Kill(entireProcessTree: true);
            throw;
        }
    }
}

#endif
