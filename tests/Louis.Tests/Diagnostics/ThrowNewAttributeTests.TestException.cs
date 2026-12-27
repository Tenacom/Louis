// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

using Louis.Diagnostics;

internal partial class ThrowNewAttributeTests
{
    private sealed partial class TestException : Exception
    {
        // ReSharper disable once MemberCanBePrivate.Local // a ThrowNew method has the accessibility of its constructor
        [ThrowNew]
        public TestException()
        {
        }

        // ReSharper disable once MemberCanBePrivate.Local // a ThrowNew method has the accessibility of its constructor
        [ThrowNew]
        public TestException(string message)
            : base(message)
        {
        }

        // ReSharper disable once MemberCanBePrivate.Local // a ThrowNew method has the accessibility of its constructor
        [ThrowNew]
        public TestException(string message, Exception? innerException)
            : base(message, innerException)
        {
        }
    }
}
