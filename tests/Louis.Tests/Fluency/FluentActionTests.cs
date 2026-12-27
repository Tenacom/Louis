// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Text;
using Louis.Fluency;

internal sealed class FluentActionTests
{
    [Test]
    public async Task FluentAction_WithOneArgument_ConvertsToMoreDerivedArgumentType()
    {
        static StringBuilder Append(StringBuilder sb, object a) => sb.Append(a);

        FluentAction<StringBuilder, object> general = Append;

        FluentAction<StringBuilder, string> specific = general;
        var result = specific(new StringBuilder(), "a");

        await Assert.That(result.ToString()).IsEqualTo("a");
    }

    [Test]
    public async Task FluentAction_WithTwoArguments_ConvertsToMoreDerivedArgumentTypes()
    {
        static StringBuilder Append(StringBuilder sb, object a1, object a2) => sb.Append(a1).Append(a2);

        FluentAction<StringBuilder, object, object> general = Append;

        FluentAction<StringBuilder, string, string> specific = general;
        var result = specific(new StringBuilder(), "a", "b");

        await Assert.That(result.ToString()).IsEqualTo("ab");
    }

    [Test]
    public async Task FluentAction_WithThreeArguments_ConvertsToMoreDerivedArgumentTypes()
    {
        static StringBuilder Append(StringBuilder sb, object a1, object a2, object a3) => sb.Append(a1).Append(a2).Append(a3);

        FluentAction<StringBuilder, object, object, object> general = Append;

        FluentAction<StringBuilder, string, string, string> specific = general;
        var result = specific(new StringBuilder(), "a", "b", "c");

        await Assert.That(result.ToString()).IsEqualTo("abc");
    }

    [Test]
    public async Task FluentAction_WithFourArguments_ConvertsToMoreDerivedArgumentTypes()
    {
        static StringBuilder Append(StringBuilder sb, object a1, object a2, object a3, object a4)
            => sb.Append(a1).Append(a2).Append(a3).Append(a4);

        FluentAction<StringBuilder, object, object, object, object> general = Append;

        FluentAction<StringBuilder, string, string, string, string> specific = general;
        var result = specific(new StringBuilder(), "a", "b", "c", "d");

        await Assert.That(result.ToString()).IsEqualTo("abcd");
    }
}
