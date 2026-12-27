// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace Louis.Processes;

// For a signature that needs no marshalling, such as the ones below, LibraryImport generates this same DllImport.
#pragma warning disable SYSLIB1054 // Use LibraryImportAttribute instead of DllImportAttribute

partial class ConsoleUtility
{
    private static class NativeMethods
    {
        [DllImport("kernel32.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [SupportedOSPlatform("windows")]
        internal static extern uint GetOEMCP();

#if NET8_0_OR_GREATER
        [DllImport("kernel32.dll", ExactSpelling = true)]
        [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
        [SupportedOSPlatform("windows")]
        internal static extern uint GetConsoleOutputCP();
#endif
    }
}
