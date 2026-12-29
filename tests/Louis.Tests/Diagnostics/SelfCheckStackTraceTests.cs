// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

#if NET6_0_OR_GREATER

using Louis.Diagnostics;

// SelfCheck has StackTraceHiddenAttribute in every build of Louis.
// The runtime honors the attribute in the builds for .NET 6 and later alone.
internal sealed class SelfCheckStackTraceTests
{
    [Test]
    public async Task Fail_HidesSelfCheckFromStackTrace()
    {
        var exception = Assert.Throws<InternalErrorException>(static () => SelfCheck.Fail("Something failed."));

        var stackTrace = await Assert.That(exception.StackTrace).IsNotNull();
        await Assert.That(stackTrace).DoesNotContain("SelfCheck.Fail");
    }
}

#endif
