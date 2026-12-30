# Architecture

This document says where code goes and how the projects reference each other. Read it before you add a project or a reference.

## Folders

| Path | Content |
|---|---|
| `src/Blazor/` | The package `ABox.Vsa.Blazor`. The root has only `BlazorInstaller` |
| `src/Blazor/Views/` | The components that show presenters, and the endpoints of the views |
| `src/Blazor/Browser/` | The requests to the browser, and their handler |
| `src/Blazor/Circuits/` | The synchronization context of a circuit, for the message scope |
| `src/Blazor/buildTransitive/` | The property that adds the script of Blazor to the generated app of AppHost |
| `src/Directory.Build.props` | Version and package data |
| `tests/Blazor.Tests/` | The tests of `ABox.Vsa.Blazor` |
| `tests/Packages/` | A web app that uses only the package |
| `scripts/` | The version and the API check. They are base files: follow `docs/workflow.md` |
| `docs/` | The guides |

## References

- `ABox.Vsa.Blazor` references `ABox.Vsa` and ASP.NET Core. It uses no type of AppHost.
- `ABox.Vsa` never references this repository.
- A type that each view technology can use goes in `ABox-labs/vsa`, not here.

## Build output

- Build output, packages and test results go to `artifacts/`.
- Git ignores this folder. Never commit a generated file.
