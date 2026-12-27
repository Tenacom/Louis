// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using Louis;

internal sealed class StringExtensionsTests
{
    [Test]
    [Arguments(null, true)]
    [Arguments("", true)]
    [Arguments(" ", false)]
    [Arguments(" \t\r\n", false)]
    [Arguments("\u00A0", false)]
    [Arguments("a", false)]
    [Arguments(" a ", false)]
    public async Task IsNullOrEmpty_ReturnsWhetherStringIsNullOrEmpty(string? text, bool expected)
    {
        await Assert.That(text.IsNullOrEmpty()).IsEqualTo(expected);
    }

    [Test]
    [Arguments(null, true)]
    [Arguments("", true)]
    [Arguments(" ", true)]
    [Arguments(" \t\r\n", true)]
    [Arguments("\u00A0", true)]
    [Arguments("a", false)]
    [Arguments(" a ", false)]
    public async Task IsNullOrWhiteSpace_ReturnsWhetherStringIsNullOrWhiteSpace(string? text, bool expected)
    {
        await Assert.That(text.IsNullOrWhiteSpace()).IsEqualTo(expected);
    }

    // The two tests below check the null state of a string after a call.
    // Without NotNullWhen on the parameter of the method, text[0] does not compile.
    [Test]
    [Arguments(null, null)]
    [Arguments("abc", 'a')]
    public async Task IsNullOrEmpty_WhenFalse_TellsCompilerThatStringIsNotNull(string? text, char? expected)
    {
        char? firstChar = text.IsNullOrEmpty() ? null : text[0];

        await Assert.That(firstChar).IsEqualTo(expected);
    }

    [Test]
    [Arguments(null, null)]
    [Arguments("abc", 'a')]
    public async Task IsNullOrWhiteSpace_WhenFalse_TellsCompilerThatStringIsNotNull(string? text, char? expected)
    {
        char? firstChar = text.IsNullOrWhiteSpace() ? null : text[0];

        await Assert.That(firstChar).IsEqualTo(expected);
    }
}
