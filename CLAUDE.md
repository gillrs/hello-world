# CLAUDE.md

Guidance for AI assistants working in this repository.

## Current state

`gillrs/hello-world` holds a .NET 10 C# console app: the basis for a menu-driven
utility application.

```
.
├── UtilityApp.slnx
├── src/UtilityApp/
│   ├── Program.cs        # Registers the menu actions and starts the menu
│   ├── Menu/             # IMenuAction and ConsoleMenu
│   └── Actions/          # One class per utility
├── README.md
└── CLAUDE.md
```

There are no external NuGet packages, test project, linter or CI configuration.

## Commands

Requires the .NET 10 SDK. Run from the repository root.

```
dotnet build
dotnet run --project src/UtilityApp
```

## Adding a utility

1. Add a class in `src/UtilityApp/Actions/` that implements `IMenuAction`.
2. Register it in `Program.cs`; menu numbers follow the order of the array.

Actions use the `TextReader` and `TextWriter` passed in (not `Console` directly)
and pass the `CancellationToken` to async work so Ctrl+C returns to the menu.

## Development workflow

- The default branch is `master` (not `main`).
- Make changes on a feature branch and merge into `master` through a pull
  request, as was done for PR #1 (`readme-edit`).
- AI assistants: do not push to `master` directly, and open a pull request only
  when asked.

## Conventions

- Nullable reference types and implicit usings are on; warnings are errors.
- File-scoped namespaces matching the folder path.
- Commit messages: a short summary line that says what changed.

## Keeping this file current

Update this file in the same change that introduces any of the following:

- source code or a new top-level directory (update the structure above)
- a language, framework or package manager
- build, run, test or lint commands (record the exact commands)
- CI workflows, environment variables or setup steps
- naming, branching or review conventions

Never put secrets, connection strings or client data in this repository.
