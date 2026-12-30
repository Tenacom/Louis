# Repository

This file is specific to this repository. Rewrite it when `.claude` is copied to another repository.

`git-host.md` says what a Git host is, and how to tell the platforms apart. This file names the Git host of this repository, and says what the host holds.

## The Git host

The Git host of this repository is `github.com`, which runs GitHub.

The host file is therefore `.claude/hosts/github.md`.

`GitHost` in `tools/ProjectFacts.cs` holds the platform too, as `GitHub`, for `lint-docs.cs`. Change this section and `GitHost` together.

## The upstream repository

The upstream repository is `Tenacom/Louis`. The issues, the PRs, and the releases are there, and CI runs there.

In a command of the host file, `<owner>/<repo>` is therefore `Tenacom/Louis`.

## The fork

A PR branch goes to the fork of the contributor, and not to the upstream repository. The fork is the `origin` remote of the clone.

A fork of a GitHub repository is on the same host. `origin` is therefore on `github.com` too.

The name of the fork depends on the contributor, so do not assume it. Run `git remote -v` once per session, when you need the name.

## CI

CI is GitHub Actions. The workflows are under `.github/workflows/`.

`ci.yml` builds the solution and runs the tests, at every push to the branch of a PR. Each of its jobs posts a check on the PR.

`ci.yml` also uploads the coverage reports to Codecov. Codecov then posts checks of its own, covered by `pr-checks.md`.

## The repository of the organization

`Tenacom/.github` holds the files shared by every repository of the Tenacom organization. The definitions of the labels are there, and so are the templates of an issue and of a PR.

This repository holds none of them.

## Labels

The labels are the same in every repository of the organization.

[`manage-your-labels.yml`](https://raw.githubusercontent.com/Tenacom/.github/refs/heads/main/manage-your-labels.yml) of `Tenacom/.github` defines them. A workflow of `Tenacom/.github` creates them in every repository.

The file gives each label a description, which says what the label is for. Read the file before you choose a label.

Do not create a label in this repository. A new label is a change to `manage-your-labels.yml`, decided by the maintainer.

### Label scopes

The scope separator is `:`, as in `area:docs`. The file has these scopes:

- `area` names the part of the repository affected by an issue or a PR.
- `closed-as` names the reason for closing an issue without a change.

### Who applies a label

The `label-pull-requests.yml` workflow applies labels to a PR, from the files changed by the PR.

`.github/labeler.yml` lists the labels applied by the workflow, each with its paths. A PR gets a label when it changes a file under one of those paths. For example, a PR with a change under `docs/` gets `area:docs`.

Every other label of a PR is applied by hand. So is every label of an issue.

An issue template names its labels in its `labels` member. GitHub applies them to an issue created in its web UI alone. Apply them yourself to an issue created with the client of the host file.

## Templates

The issue templates and the PR template are in `Tenacom/.github`. Each link below leads to the source of one.

- [Bug report](https://raw.githubusercontent.com/Tenacom/.github/refs/heads/main/.github/ISSUE_TEMPLATE/01_bug_report.yml)
- [Enhancement proposal](https://raw.githubusercontent.com/Tenacom/.github/refs/heads/main/.github/ISSUE_TEMPLATE/02_enhancement_proposal.yml)
- [Documentation issue](https://raw.githubusercontent.com/Tenacom/.github/refs/heads/main/.github/ISSUE_TEMPLATE/03_doc_issue.yml)
- [Documentation request](https://raw.githubusercontent.com/Tenacom/.github/refs/heads/main/.github/ISSUE_TEMPLATE/04_docs_request.yml)
- [PR template](https://raw.githubusercontent.com/Tenacom/.github/refs/heads/main/.github/PULL_REQUEST_TEMPLATE.md)
