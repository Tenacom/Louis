// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

// ReSharper disable once CheckNamespace // The C# compiler looks for the attribute by its namespace and its name.
namespace System.Security;

// The C# compiler gives a method with this attribute the metadata flag RequireSecObject.
// The runtime takes a method with the flag for one that looks for its caller on the stack.
// It makes no tail call to the method, and does not inline the method or its caller, so the frame of the caller stays on the stack.
// The BCL gives the attribute to methods such as Assembly.GetCallingAssembly. Its attribute is internal, hence this one.
// Source: CEEInfo::canTailCall and CEEInfo::getMethodAttribsInternal,
// https://github.com/dotnet/runtime/blob/v10.0.0/src/coreclr/vm/jitinterface.cpp
[AttributeUsage(AttributeTargets.Method, Inherited = false)]
internal sealed class DynamicSecurityMethodAttribute : Attribute;
