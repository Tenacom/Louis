# PR checks

This file is specific to this repository. Rewrite it when `.claude` is copied to another repository.

A review reads this file when a check of a PR fails, as `skills/review-pr/procedure.md` says. So do the self-review cycles of `workflow.md`.

Each section below covers one check, or one group of checks, whose failure does not stop a review by itself. A check with no section stops a review when it fails.

## `codecov/patch` and `codecov/project`

Codecov posts the two checks after the workflow `ci.yml` uploads the coverage reports.

`codecov/project` fails when the coverage of the whole solution decreases.

`codecov/patch` fails when the lines added or changed by the PR are covered below the target.

Either check can fail on a PR that adds no untested code. A reformat is an example. It fails `codecov/project` when it removes covered lines, and `codecov/patch` when it changes lines not covered by a test.

A failure of either check therefore does not stop a review by itself. Look for the untested code written by the PR instead. The sections below say what to report, and how to find that code.

### What a review reports

A patch line is a line added or changed by the PR. A patch line is uncovered when Codecov reports a miss or a partial for it.

An uncovered patch line with code written by the PR breaks the first rule of `testing.md`: code gets tested. Report one finding per file, anchored at those lines. In the finding, name what the untested path does.

An uncovered patch line may hold code only moved or reformatted by the PR. Such a line produces no finding. No test covered its code before the PR, so the missing test is outside the scope of the PR.

A decrease of the coverage of the whole solution produces no finding by itself, whatever its size. A line not changed by the PR is outside its scope.

Do not mention an ignored failure in the review. The author sees the failed check on the PR page.

### The Codecov API

The source for both checks is the Codecov REST API. The repository is public, so the API needs no token.

Read the API with `curl`, and filter the output with `jq`.

The sections below hold the commands of a review, in order.

### The files with uncovered patch lines

Read the comparison of the PR.

```bash
curl -s 'https://api.codecov.io/api/v2/github/<owner>/repos/<repo>/compare/?pullid=<n>'
```

The response holds the commit of the comparison in `head_commit`. Codecov replaces the comparison at every upload. When `head_commit` differs from the head commit of the PR, wait and read again, as for a pending check.

The response holds one entry per file of the coverage reports in `files`. An entry has the path of the file in `name.head`. It has the counts for the patch lines of the file in `totals.patch`.

A file with uncovered patch lines has a non-zero sum of `misses` and `partials` in `totals.patch`. This filter lists the paths of those files.

```bash
jq -r '.files[] | select(.totals.patch != null and (.totals.patch.misses + .totals.patch.partials) > 0) | .name.head'
```

### The uncovered patch lines of a file

For each file with uncovered patch lines, read the lines of the file.

```bash
curl -s 'https://api.codecov.io/api/v2/github/<owner>/repos/<repo>/compare/file/<path>?pullid=<n>'
```

The URL is in single quotes, because the name of the file of a generic type holds a backtick.

The response holds one entry per line of the file in `lines`. An entry has three members of use here:

- `number.head` holds the line number.
- `added` is `true` for a patch line.
- `coverage.head` holds the coverage of the line.

The coverage of a line is one of these values:

- `0` for a hit;
- `1` for a miss;
- `2` for a partial;
- `null` for a line with no code.

This filter lists the numbers of the uncovered patch lines.

```bash
jq -c '[.lines[] | select(.added and (.coverage.head == 1 or .coverage.head == 2)) | .number.head]'
```

### The code at an uncovered patch line

Read the code at the uncovered patch lines, and the diff of the file.

```bash
git diff <remote>/<base>...HEAD -- '<path>'
```

The diff shows whether the PR wrote the code of a line, or only moved or reformatted it. In a file added by the PR, the PR wrote every line.
