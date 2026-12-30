# Terminology

This file is specific to this repository. Rewrite it when `.claude` is copied to another repository.

This file holds the names of the things in this repository, in one table.

Use the name of a thing in every kind of prose: documentation, chat, commit messages, issues, and code comments. `output-styles/simple-tech.md` asks for one term per concept, and the table says which term that is.

Each row describes a thing, and gives its name. The "Not" column gives the names to avoid for the thing.

A thing may have no row. "Names" in `rules/common/documentation.md` says how to name such a thing, and when to add a row for it.

| Thing                                                                                         | Name                       | Not                                      |
| --------------------------------------------------------------------------------------------- | -------------------------- | ---------------------------------------- |
| The project and its family of packages, in documentation, XML comments, and package metadata  | L.o.U.I.S.                 | Louis                                    |
| The project and its family of packages, in every other context                                | Louis                      | L.o.U.I.S.                               |
| The package built from `src/Louis`                                                            | `Louis`                    | the core package, the main package       |
| The package built from `src/Louis.Hosting`                                                    | `Louis.Hosting`            | the hosting package                      |
| The package built from `src/Louis.Testing`                                                    | `Louis.Testing`            | the testing package, the test package    |
| A moniker of a framework targeted by a project, such as `net48` or `netstandard2.0`           | target framework           | TFM, platform, target                    |
| The root directory of the repository, as Buildvana names it                                   | home directory             | repository root, solution directory      |
| An exception that must not be handled, as `IsCriticalError` defines it                        | critical error             | critical exception, fatal exception      |
| A cause of an exception, or the exception itself, as `GetCausingExceptions` defines them      | causing exception          | inner exception, root cause              |
| The phases of an `AsyncService`, run by `SetupAsync`, `ExecuteAsync`, and `TeardownAsync`     | setup, execution, teardown | start, run, stop                         |
| A C# string literal of a `StringLiteralKind`, produced by `ToLiteral` or `AppendLiteral`      | string literal             | quoted string, escaped string            |
| The replacement of a range of a text with another text, as a `TextEdit` describes it          | edit                       | text change, patch                       |
| The bytes at the start of a text file that identify its encoding                              | byte order mark            | BOM, preamble                            |
| A line that is empty, or holds white space alone, as `char.IsWhiteSpace` defines it           | blank line                 | white line, void line                    |
| The run mode in which `ProcessRunner` redirects the standard streams of the child process     | capture mode               | captured mode, redirected mode           |
| The run mode in which the child process shares the standard streams of the current process    | inherited mode             | inherit mode, pass-through mode          |
| The `TimeProvider` used by a `Deadline` to measure time                                       | clock                      | time provider, time source               |
| An instant on a clock after which an operation gives up, as a `Deadline` represents it        | deadline                   | timeout, expiry time                     |
| A method of `Param` that checks an argument and returns its value, such as `NotNull`          | direct check               | simple check, guard                      |
| A check that follows a method such as `Param.Check` in a chain, as an extension member        | chain check                | fluent check, chained check              |
| A method named `ThrowNew`, which throws a new exception built from its arguments              | `ThrowNew` method          | throw helper, thrower                    |
| The part of the `Louis` package that adds `ThrowNew` methods to a project                     | source generator           | code generator, generator                |
| A type that implements a contract of `Louis` for a test, in place of the real implementation  | test double                | mock                                     |
| A `PublicAPI.Shipped.txt` or `PublicAPI.Unshipped.txt` file                                   | public API file            | API file                                 |
| The code under `#if` that serves one group of target frameworks                               | framework-specific code    | platform-specific code, conditional code |
| A package that supplies a BCL type to a target framework that lacks it                        | polyfill                   | shim, compatibility package              |
| A test project for the frameworks that run its package, such as `tests/Louis.Tests`           | main test project          | test project proper, full test project   |
| A test project that compiles the files of a main test project against a `netstandard` build   | `netstandard` test project | flavor project, mirror project           |
| The documentation of the public API, generated from the XML comments of the code              | API reference              | API documentation, API docs              |
| The site that holds the API reference and the pages under `docs/`                             | documentation site         | docs site, website                       |
| The page of the documentation site built from `docs/index.md`                                 | home page                  | index, landing page                      |
| The part of the documentation site that describes the stable release with the highest version | stable part                | stable site, release documentation       |
| The part of the documentation site that describes the highest release, stable or prerelease   | preview part               | preview site, prerelease documentation   |
| A documentation file in the register of `output-styles/informal-tech.md`                      | informal document          | non-technical documentation, article     |
