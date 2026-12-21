# CLAUDE.md

Guidance for AI assistants working in this repository.

## Current state

`gillrs/hello-world` is a starter/practice repository. It contains documentation only:

```
.
├── README.md   # Project title and a short placeholder description
└── CLAUDE.md   # This file
```

There is no application code, dependency manifest, build system, test suite,
linter or CI configuration, and no technology stack has been chosen.

- Do not assume a language or framework. Ask before scaffolding one.
- Do not report builds or tests as passing: there is nothing to run.

## Development workflow

- The default branch is `master` (not `main`).
- Make changes on a feature branch and merge into `master` through a pull
  request, as was done for PR #1 (`readme-edit`).
- AI assistants: do not push to `master` directly, and open a pull request only
  when asked.

## Conventions

No coding conventions are established yet. For commit messages, write a short
summary line that says what changed, such as `Update README.md`.

## Keeping this file current

Update this file in the same change that introduces any of the following:

- source code or a new top-level directory (update the structure above)
- a language, framework or package manager
- build, run, test or lint commands (record the exact commands)
- CI workflows, environment variables or setup steps
- naming, branching or review conventions

Never put secrets, connection strings or client data in this repository.
