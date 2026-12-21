// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET8_0_OR_GREATER

using System.Reflection;
using System.Text;
using Louis.Processes;

internal sealed class ProcessRunOptionsTests
{
    private static readonly PropertyInfo[] Properties = typeof(ProcessRunOptions).GetProperties();

    [Test]
    public async Task Constructor_SetsDefaults()
    {
        var options = new ProcessRunOptions();

        await Assert.That(options.Environment).IsNull();
        await Assert.That(options.WorkingDirectory).IsNull();
        await Assert.That(options.InheritStandardStreams).IsFalse();
        await Assert.That(options.StandardInput).IsNull();
        await Assert.That(options.OutputEncoding).IsNull();
        await Assert.That(options.OnStandardOutputLine).IsNull();
        await Assert.That(options.OnStandardErrorLine).IsNull();
        await Assert.That(options.ThrowOnNonZeroExitCode).IsTrue();
    }

    [Test]
    public async Task CopyConstructor_WithNullOther_ThrowsArgumentNullException()
    {
        static void Act()
        {
            // ! Null on purpose: testing null detection
            _ = new ProcessRunOptions(null!);
        }

        await Assert.That(Act).Throws<ArgumentNullException>().WithParameterName("other");
    }

    [Test]
    public async Task CopyConstructor_CopiesEveryProperty()
    {
        var source = CreateOptionsWithEveryPropertySet();

        var copy = new ProcessRunOptions(source);

        // A property that the source leaves at its default value would match in the copy even when the constructor skips it.
        var allPropertyNames = Properties.Select(static property => property.Name);
        await Assert.That(GetDifferingProperties(source, new ProcessRunOptions())).IsEquivalentTo(allPropertyNames);
        await Assert.That(GetDifferingProperties(copy, source)).IsEmpty();
    }

    [Test]
    public async Task CopyConstructor_WithObjectInitializer_ChangesTheNamedPropertyAlone()
    {
        var source = CreateOptionsWithEveryPropertySet();

        var copy = new ProcessRunOptions(source) { WorkingDirectory = "other directory" };

        await Assert.That(copy.WorkingDirectory).IsEqualTo("other directory");
        await Assert.That(GetDifferingProperties(copy, source)).IsEquivalentTo([nameof(ProcessRunOptions.WorkingDirectory)]);
    }

    private static ProcessRunOptions CreateOptionsWithEveryPropertySet()
        => new()
        {
            Environment = new Dictionary<string, string?> { ["NAME"] = "value" },
            WorkingDirectory = "directory",
            InheritStandardStreams = true,
            StandardInput = Stream.Null,
            OutputEncoding = Encoding.UTF8,
            OnStandardOutputLine = static _ => { },
            OnStandardErrorLine = static _ => { },
            ThrowOnNonZeroExitCode = false,
        };

    private static string[] GetDifferingProperties(ProcessRunOptions first, ProcessRunOptions second)
        => [
            .. Properties
                .Where(property => !Equals(property.GetValue(first), property.GetValue(second)))
                .Select(static property => property.Name),
        ];
}

#endif
