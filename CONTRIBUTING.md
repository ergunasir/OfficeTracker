# Contributing

Changes reach `main` only through pull requests; nobody pushes to it directly.

## Before you open a pull request

1. Open an issue with the **User story** template. Describe who needs the change, what it should do,
   why, and how we will know it is done.
2. Fork the repository and make the change on a branch.
3. Open a pull request against `main` and write `Closes #<issue number>` in its description.

## What a pull request needs before it can merge

- **User story:** the `user-story` check passes only when the pull request closes an open issue
  labelled `user-story`. Without one the pull request cannot merge, even after it is approved.
- **CI:** `build-and-test` and `docker` must pass. The build treats warnings as errors, so StyleCop
  and analyzer findings fail it. Run `dotnet build` and `dotnet test` locally first.
- **The maintainer's merge:** only the maintainer can merge. CI runs on a fork's pull request after
  the maintainer approves the run.
- **Resolved review comments.**

Pull requests are squash-merged, so `main` gets one commit per pull request.

## Code

- Code, comments and commit messages are in English. User-facing text lives in the resource files
  under `src/OfficeTracker/Resources`, in English and Turkish.
- Follow the existing structure (see *Project layout* in the README) and add tests for behaviour changes.
