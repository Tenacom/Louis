// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET5_0_OR_GREATER
using System;
#endif
using System.Diagnostics.CodeAnalysis;
#if !NET5_0_OR_GREATER
using System.Runtime.InteropServices;
#endif
using System.Text;
using Louis.Text;

namespace Louis.Processes;

/// <summary>
/// <para>Provides utility members to work with the console.</para>
/// </summary>
public static partial class ConsoleUtility
{
    /// <summary>
    /// Gets the encoding that a new console of the system starts with.
    /// </summary>
    /// <value>
    /// On Windows, the encoding of the OEM code page of the system.
    /// On every other operating system, UTF-8 without a byte order mark.
    /// </value>
    /// <remarks>
    /// <para>A console program that sets no encoding writes its redirected output with the encoding of its console.
    /// On Windows, a child process started with <see cref="System.Diagnostics.ProcessStartInfo.CreateNoWindow"/>
    /// set to <see langword="true"/> gets a console of its own, which starts with this encoding,
    /// whatever the encoding of the console of its parent.
    /// This encoding therefore decodes the output of such a child.</para>
    /// <para>The <see cref="System.Diagnostics.Process"/> class decodes redirected output with the encoding
    /// of the console of the current process by default, or with the ANSI code page of the system
    /// when the current process has no console. Neither is the encoding such a child writes with.</para>
    /// <para>A child process that shares the console of its parent writes with the encoding of that console,
    /// which may differ from this encoding.</para>
    /// <para>This property needs no call to <see cref="Encoding.RegisterProvider"/>.</para>
    /// <para>The encoding returned by this property never writes a byte order mark.</para>
    /// </remarks>
    public static Encoding SystemDefaultEncoding { get; } = GetSystemDefaultEncoding();

#if NET8_0_OR_GREATER
    // Returns null when the current process has no console, and on every operating system other than Windows.
    // Console.OutputEncoding keeps the first value it reads, and does not see a change that another process makes.
    internal static Encoding? GetCurrentConsoleEncoding()
    {
        if (!OperatingSystem.IsWindows())
        {
            return null;
        }

        // GetConsoleOutputCP returns 0 when the process has no console.
        var codePage = (int)NativeMethods.GetConsoleOutputCP();
        return codePage == 0 ? null : GetCodePageEncoding(codePage);
    }
#endif

    // ExcludeFromCodeCoverageAttribute has no Justification before .NET 5. The justification below holds for every build.
#if NET5_0_OR_GREATER
    [ExcludeFromCodeCoverage(Justification = "The path taken depends on the operating system and on its OEM code page.")]
#else
    [ExcludeFromCodeCoverage]
#endif
    private static Encoding GetSystemDefaultEncoding()
    {
#if NET5_0_OR_GREATER
        if (!OperatingSystem.IsWindows())
#else
        if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
#endif
        {
            return Utf8Utility.Utf8NoBomEncoding;
        }

        // A new console starts with the OEM code page of the system. MSBuild decodes the output of a tool the same way:
        // see EncodingUtilities.CurrentSystemOemEncoding in https://github.com/dotnet/msbuild/blob/main/src/Framework/EncodingUtilities.cs
        return GetCodePageEncoding((int)NativeMethods.GetOEMCP());
    }

    // CodePagesEncodingProvider returns null for the encodings that the runtime has built in.
    // Of these, a console can have US-ASCII (code page 20127), ISO 8859-1 (28591), and UTF-8 (65001).
    private static Encoding GetCodePageEncoding(int codePage)
        => CodePagesEncodingProvider.Instance.GetEncoding(codePage)
            ?? (codePage is 20127 or 28591 ? Encoding.GetEncoding(codePage) : Utf8Utility.Utf8NoBomEncoding);
}
