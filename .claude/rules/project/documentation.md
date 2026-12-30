# Documentation inventory

This file is specific to this repository. Rewrite it when `.claude` is copied to another repository.

`rules/common/documentation.md` holds the rules for the documentation. This file holds the facts of this repository that those rules rely on: the documentation files, the layout of `docs/`, the generated regions, and the documentation site.

## Files

The documentation of this repository is in these files:

- `README.md`, in the home directory;
- `CHANGELOG.md`;
- `src/<project>/NuGet-README.md`, for each packaged project;
- `graphics/README.md`, which describes the graphic elements of the project;
- every Markdown file under `docs/`.

The documentation site renders the files under `docs/`.

No other Markdown file is documentation. The files of copyright notices are examples:

- `THIRD-PARTY-NOTICES.md` holds the notices of the third-party code in the packages.
- `THIRD-PARTY-GRAPHICS.md` holds the notices of the third-party material in the graphic elements of `graphics/`.

## Pages under `docs/`

`docs/` has no subfolder. Every page sits in `docs/` itself.

The repository therefore has no shared outline. A shared outline belongs to the pages of one subfolder, as "Shared outlines" in `skills/docs/pages.md` says.

## Generated regions

The root `README.md` holds a generated region, `ALL-CONTRIBUTORS-LIST`. The region holds the table under the "Contributors" heading.

[AllContributors](https://allcontributors.org) owns the region. It is a GitHub app, installed for the whole organization, so no file of the repository runs it.

The app keeps the contributors in the `contributors` list of `.all-contributorsrc`, and builds the table from that list.

The app acts on a comment in an issue or a PR. The comment has the form `@all-contributors please add @<login> for <contribution>`. The app then opens a PR that changes both files.

## The documentation site

The repository has a documentation site. Its layout file is therefore `.claude/doc-layouts/site.md`, which describes the site in full. This section adds the facts of this repository.

Meziantou.DocumentationGenerator builds the site. The layout file calls it the generator, and so does this section.

### The URL of the site

The site is on GitHub Pages, at `https://tenacom.github.io/Louis/`. The stable part is at that URL.

`Documentation.SiteUrl` in `tools/ProjectFacts.cs` holds the same URL, for `lint-docs.cs`. Change both together.

The preview part is at `https://tenacom.github.io/Louis/preview/`.

### The API reference

The site has an API reference of every package. "The pages of the API reference" in `doc-layouts/site.md` gives the path of each page.

On the page of a type, a member present in only some builds shows its target frameworks. The XML comment of such a member still names the builds that lack it, as "The XML comment" in `architecture.md` requires.

### The generator in CI

`ci.yml` runs the generator in the job that packs, on the packages built by that job. Every warning of the generator is an error there.

A defect of an XML comment, or of a page under `docs/`, therefore fails a check of a pull request.

### The generator in a documentation session

A documentation session runs the generator before each commit, as "Outside the gate" in `doc-layouts/site.md` says. Run this command from the home directory:

```shell
dotnet Meziantou.DocumentationGenerator build --output .buildvana-temp/docgen-site --verbosity minimal
```

The generator reads the packages in `artifacts/Release`, where `bv pack` leaves them. It resolves each `cref:` link of a page against those packages, so the packages must match the code.

Run `dotnet bv pack` first in each of these cases:

- `artifacts/Release` holds no package;
- the code under `src/` changed after the last `bv pack`.
