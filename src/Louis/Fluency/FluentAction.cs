// Copyright (c) Tenacom and contributors. Licensed under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace Louis.Fluency;

#pragma warning disable SA1402 // File may only contain a single type - it would be inconvenient and gain no real benefit in this context.
#pragma warning disable SA1649 // File name should match first type name - the file groups the FluentAction delegates under one name.

/// <summary>
/// Encapsulates a method that has one parameter and returns a value of the same type as the parameter.
/// </summary>
/// <typeparam name="T">The type of both the parameter and the result of the method that this delegate encapsulates.</typeparam>
/// <param name="obj">The parameter of the method that this delegate encapsulates.</param>
/// <returns>The return value of the method that this delegate encapsulates.</returns>
public delegate T FluentAction<T>(T obj);

/// <summary>
/// Encapsulates a method that has two parameters and returns a value of the same type as the first parameter.
/// </summary>
/// <typeparam name="T">The type of both the first parameter and the result of the method that this delegate encapsulates.</typeparam>
/// <typeparam name="TArg">
/// <para>The type of the second parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <param name="obj">The first parameter of the method that this delegate encapsulates.</param>
/// <param name="arg">The second parameter of the method that this delegate encapsulates.</param>
/// <returns>The return value of the method that this delegate encapsulates.</returns>
public delegate T FluentAction<T, in TArg>(T obj, TArg arg);

/// <summary>
/// Encapsulates a method that has three parameters and returns a value of the same type as the first parameter.
/// </summary>
/// <typeparam name="T">The type of both the first parameter and the result of the method that this delegate encapsulates.</typeparam>
/// <typeparam name="TArg1">
/// <para>The type of the second parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg1"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <typeparam name="TArg2">
/// <para>The type of the third parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg2"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <param name="obj">The first parameter of the method that this delegate encapsulates.</param>
/// <param name="arg1">The second parameter of the method that this delegate encapsulates.</param>
/// <param name="arg2">The third parameter of the method that this delegate encapsulates.</param>
/// <returns>The return value of the method that this delegate encapsulates.</returns>
public delegate T FluentAction<T, in TArg1, in TArg2>(T obj, TArg1 arg1, TArg2 arg2);

/// <summary>
/// Encapsulates a method that has four parameters and returns a value of the same type as the first parameter.
/// </summary>
/// <typeparam name="T">The type of both the first parameter and the result of the method that this delegate encapsulates.</typeparam>
/// <typeparam name="TArg1">
/// <para>The type of the second parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg1"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <typeparam name="TArg2">
/// <para>The type of the third parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg2"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <typeparam name="TArg3">
/// <para>The type of the fourth parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg3"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <param name="obj">The first parameter of the method that this delegate encapsulates.</param>
/// <param name="arg1">The second parameter of the method that this delegate encapsulates.</param>
/// <param name="arg2">The third parameter of the method that this delegate encapsulates.</param>
/// <param name="arg3">The fourth parameter of the method that this delegate encapsulates.</param>
/// <returns>The return value of the method that this delegate encapsulates.</returns>
public delegate T FluentAction<T, in TArg1, in TArg2, in TArg3>(T obj, TArg1 arg1, TArg2 arg2, TArg3 arg3);

/// <summary>
/// Encapsulates a method that has five parameters and returns a value of the same type as the first parameter.
/// </summary>
/// <typeparam name="T">The type of both the first parameter and the result of the method that this delegate encapsulates.</typeparam>
/// <typeparam name="TArg1">
/// <para>The type of the second parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg1"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <typeparam name="TArg2">
/// <para>The type of the third parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg2"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <typeparam name="TArg3">
/// <para>The type of the fourth parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg3"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <typeparam name="TArg4">
/// <para>The type of the fifth parameter of the method that this delegate encapsulates.</para>
/// <para>This type parameter is contravariant. A delegate instance declared with a less derived <typeparamref name="TArg4"/>
/// can be used where this delegate type is expected.</para>
/// </typeparam>
/// <param name="obj">The first parameter of the method that this delegate encapsulates.</param>
/// <param name="arg1">The second parameter of the method that this delegate encapsulates.</param>
/// <param name="arg2">The third parameter of the method that this delegate encapsulates.</param>
/// <param name="arg3">The fourth parameter of the method that this delegate encapsulates.</param>
/// <param name="arg4">The fifth parameter of the method that this delegate encapsulates.</param>
/// <returns>The return value of the method that this delegate encapsulates.</returns>
public delegate T FluentAction<T, in TArg1, in TArg2, in TArg3, in TArg4>(
    T obj,
    TArg1 arg1,
    TArg2 arg2,
    TArg3 arg3,
    TArg4 arg4);
