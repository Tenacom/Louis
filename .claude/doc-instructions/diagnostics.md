# The diagnostics page

This file is specific to this repository. Rewrite it when `.claude` is copied to another repository.

This file is an instruction file, as "Instruction files" in `skills/docs/pages.md` defines it. It holds for one page, `docs/diagnostics.md`.

The page is a reference. It lists every diagnostic of the analyzers in the `Louis` package, with one table row and one level 3 heading per diagnostic.

## Sources

The source of the page is the code of the analyzers, under `src/Louis.Generators`.

`DiagnosticDescriptors.cs` declares each diagnostic, with its id, its title, its message, and its default severity. The analyzers next to that file hold the conditions under which each diagnostic is reported.

## The checks

A test compares the page with the code. `DiagnosticsPageTests`, in `tests/Louis.Generators.Tests`, reads the page and the descriptors of the analyzers. It fails in each of these cases:

- The table does not have one row per diagnostic, in the order of the ids, with the default severity and the title of the descriptor.
- The level 3 headings are not the ids of the diagnostics, in the same order.
- The help link of a diagnostic does not name its section of the page.

A tool compares the ids alone, without a build. Run it from the home directory after every change to the page:

```shell
dotnet run .claude/tools/lint-docs-ids.cs 'LOUIS\d{4}' docs/diagnostics.md src/Louis.Generators
```

The page passes when the tool reports no finding. The tool also reports an id that another page under `docs/` names, and that the code does not hold.

Neither check reads the text of a section. Compare the text with the code yourself.

## Conventions

- The first cell of a table row holds the id in a code span, as a link to the section of the diagnostic. The test finds a row by this form.
- A level 3 heading holds the id in a code span, and nothing else. The page has no other level 3 heading.

## The URL of the page

The help link of each diagnostic is a URL of this page, in the preview part of the documentation site. The packages that are already released hold that URL.

The generator takes the URL of a page from its title. When the title changes, keep the URL with `slug` in the front matter.
