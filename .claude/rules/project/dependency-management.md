# Dependency management

This file is specific to this repository. Rewrite it when `.claude` is copied to another repository. `buildvana.md` holds the dependency rules that hold in every repository built with Buildvana.

This file says which dependencies a package of this repository may have, and how each kind of dependency is pinned.

## Run-time dependencies

A run-time dependency of a package reaches every project that references the package. The maintainer therefore decides each run-time dependency. Do not propose one for convenience.

"Project structure" in `architecture.md` says what each package depends on. A new dependency stays within these limits:

- `Louis` gets a polyfill, and no other dependency. "Polyfills" in `architecture.md` holds the rules for a polyfill.
- `Louis.Hosting` gets a package that holds a contract it works with, such as `Microsoft.Extensions.Hosting.Abstractions`.
- `Louis.Testing` gets no dependency but `Louis`. A test project that references `Louis.Testing` then gets no test framework from it.

Other Tenacom repositories take their general-purpose types from `Louis`, as they take them from the BCL. Do not propose a dependency on another general-purpose utility library. Write the type in `Louis` instead.

## Packages released with .NET

Some run-time pins name a package released with .NET. Microsoft builds such a package in the `dotnet/runtime` repository, and releases it with each major version of .NET. Its version number is that of the .NET version.

These pins name such a package:

- `Microsoft.Bcl.AsyncInterfaces`
- `Microsoft.Bcl.Memory`
- `Microsoft.Bcl.TimeProvider`
- `Microsoft.Extensions.Hosting.Abstractions`
- `Microsoft.Extensions.Logging.Abstractions`
- `System.Text.Encoding.CodePages`

Pin each of these packages to its latest major version, in one `PackageVersion` item with no condition.

Do not hold a pin at an older major version because a package of this repository still targets the .NET version of the same number. For example, version 11.0.0 of each of these packages supports .NET 10.

### Why one pin is enough

One pin is enough because the latest major version of such a package supports every target framework of this repository.

Microsoft has a policy for these packages. A package does not drop a .NET version supported by Microsoft. Only a version of the package released after the end of that support may drop the .NET version. "Compatibility" in the [.NET Package Servicing Model](https://github.com/dotnet/core/blob/main/Documentation/policies/package-servicing.md) states the policy.

The `NetCoreAppMinimum` property applies the policy, in [`Directory.Build.props`](https://github.com/dotnet/runtime/blob/main/Directory.Build.props) of `dotnet/runtime`. Each release branch sets the property to the oldest .NET version supported by its release. The value is `net10.0` in `release/11.0`, and `net8.0` in `release/10.0` and in `release/9.0`.

This repository follows the same .NET versions. Every release has a target framework for each .NET version supported by Microsoft on the day of the release. A target framework leaves when Microsoft ends the support of its .NET version. "The target frameworks of a package" in `architecture.md` holds both rules.

The latest major version of a pinned package therefore supports every `net<major>.<minor>` target framework of this repository.

The other target frameworks need no pin of their own either. Each of the pinned packages has a build for .NET Standard 2.0, and one for .NET Framework 4.6.2. These builds serve the `netstandard` and .NET Framework target frameworks of this repository.

### What "supports a target framework" means

A package released with .NET supports a target framework when a project with that target framework builds without this warning:

```text
<package> <version> doesn't support <target framework> and has not been tested with it.
```

A successful restore proves nothing. On a .NET version older than `NetCoreAppMinimum`, the package restores through its `netstandard2.0` build. The warning is then the only sign that the package does not support the target framework.

### The exception

One kind of target framework can need a pin of its own: that of a .NET version no longer supported by Microsoft. Such a target framework is due to leave `TargetFrameworks`, and it can still be there when the pins move. The latest major version of a package may then give the warning above on it.

When it does, the target framework gets a `PackageVersion` item of its own. The item has a condition on `TargetFramework`, and the highest version that builds without the warning. Remove the item when the target framework is removed.

### Moving to a new major version

The move of a pin to a new major version is made by hand. The default update policy, `minor`, keeps a pin within its major version.

The move is also the only moment when the support of a target framework can change. A patch release keeps the target frameworks of its major version.

### Which packages the policy covers

The policy covers the packages built from `src/libraries` in `dotnet/runtime`, and no others.

The prefix of a package name does not tell whether the policy covers the package. `Microsoft.Extensions.Http` is covered, and `Microsoft.Extensions.Http.Resilience` is not.

Before you add a dependency whose version number is that of a .NET version, check whether the policy covers it. The policy covers a package when both of these hold:

- The release branch of `dotnet/runtime` for the latest .NET version has the project `src/libraries/<package>/src/<package>.csproj`. For .NET 11, the folder is `https://github.com/dotnet/runtime/tree/release/11.0/src/libraries/<package>`.
- That project sets `IsPackable` to `true`.

When the policy covers a new dependency, add its pin to the list at the top of this section.

The policy does not cover these packages:

- The packages built in `dotnet/maintenance-packages`, which have version numbers of their own. `System.Memory`, `System.Threading.Tasks.Extensions`, `System.Buffers`, `System.Runtime.CompilerServices.Unsafe`, and `Microsoft.Bcl.HashCode` are examples.
- The ASP.NET Core and Entity Framework Core packages. They have the version number of a .NET version, but each major version targets one .NET version. For example, `Microsoft.EntityFrameworkCore` 11.0.0 targets `net11.0` alone.
- The `dotnet/extensions` packages, such as `Microsoft.Extensions.Http.Resilience`. They are serviced on their latest version alone, and choose their own target frameworks.

## Development dependencies

A development dependency is a package used by the build of a project. It is no dependency of the package built from the project.

### What an SDK supplies

Some development dependencies need no pin, because an SDK supplies them:

- Buildvana SDK adds the analyzers to every project, with their versions. `Directory.Packages.props` therefore pins none of them.
- The .NET SDK bundles SourceLink. `src/Common.props` therefore references no SourceLink package.

### `PolySharp`

`PolySharp` is a development dependency of `Louis`. It generates source code, and the compiler builds that code into the assemblies of the `Louis` package.

`THIRD-PARTY-NOTICES.md` therefore carries the MIT notice of `PolySharp`.

### The packages of Roslyn

`Microsoft.CodeAnalysis.CSharp` and `Microsoft.CodeAnalysis.Analyzers` are development dependencies of `Louis.Generators`.

The pin of `Microsoft.CodeAnalysis.CSharp` names the oldest compiler that can load `Louis.Generators`. The assembly of `Louis.Generators` does not bring the Roslyn assemblies with it. The compiler supplies its own when it loads a source generator.

The pin has a counterpart in each of these files:

- `buildvana.jsonc` sets the `disable` policy on the pin.
- `Louis.csproj` packs the assembly in the `roslyn<version>` folder of the same version.

A move of the pin leaves out every older compiler. The maintainer therefore decides the move, and the folder moves in the same commit.

## Test dependencies

The "Test dependencies" group of `Directory.Packages.props` pins the packages referenced by the test projects alone.

### The test framework

`TUnit` is the test framework, as `testing.md` says. The group pins `TUnit`, and no other package of the test framework.

The other packages are dependencies of `TUnit`. `TUnit.Engine`, `TUnit.Assertions`, and `Microsoft.Testing.Extensions.CodeCoverage` are examples.

### The other packages of the group

The group pins these packages too:

- `Basic.Reference.Assemblies.NetStandard20` holds the reference assemblies that `Louis.Generators.Tests` compiles source text against.
- `Microsoft.Extensions.TimeProvider.Testing` holds `FakeTimeProvider`, the clock of the tests that measure time.

`Microsoft.Extensions.TimeProvider.Testing` comes from `dotnet/extensions`. "Packages released with .NET" therefore does not cover it.

### A polyfill in a `netstandard` test project

A `netstandard` test project may reference a polyfill itself, as "Test projects" in `architecture.md` says. NuGet restore does not follow the `netstandard2.0` build of `Louis`, and "Every build of a package gets tested" in `testing.md` says why.

The reference uses the pin of the polyfill in the "Run-time dependencies" group. The polyfill gets no pin in the "Test dependencies" group.
