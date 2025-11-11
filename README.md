# Text/Menu Game Concept Generator

A .NET 9 console application that assembles text-driven game concepts from curated tag catalogs. It supports fully random rolls, guided manual selection, catalog browsing, and JSON/Markdown exports for the last generated concept.

## Requirements
- .NET SDK 9.0+
- Windows, macOS, or Linux terminal

## Getting Started
```bash
# Restore, build, and test
./build.sh           # or build.cmd on Windows

# Run with optional flags
dotnet run --project src/UiGameGenerator -- --seed 42 --export exports/concept --markdown
```

### CLI Flags
- `--seed <number>` – use deterministic randomness for repeatable output.
- `--export <path>` – preset the base file name/directory used during menu exports.
- `--markdown` – automatically export Markdown alongside JSON when using option 4.
- `--help` – display inline usage instructions.

## Main Menu
1. **Generate random game concept** – obeys the selection rules from the spec.
2. **Manual tag selection** – pick specific tags or defer to random per bucket.
3. **View tag catalogs** – lists IDs, labels, and descriptions for every tag.
4. **Export last concept** – writes JSON (and optional Markdown) for the latest concept.
5. **Exit** – quit the program.

## Exports
Exports default to `./concept-<timestamp>` unless you provide a name during option 4 or pass `--export` when launching. Each export produces JSON and optionally Markdown. Sample exports live under `samples/` for quick reference.

## Project Layout
This repository follows the structure outlined in `docs/dotnetlayout.md`:
- `src/UiGameGenerator` – console app, catalog loader, generator logic, and UI components.
- `tests/UiGameGenerator.Tests` – xUnit tests that validate generation rules.
- `docs/` – specification and layout references.
- `samples/` – example concept exports.
- `build.sh` / `build.cmd` – helper scripts for local builds.

## Testing
```bash
dotnet test UiGameGenerator.sln
```
Tests cover generator integrity (bucket counts) and manual overrides. Add more coverage when extending the generator or catalog rules.

## Export Formats
- **JSON** – mirrors the `GameConcept` model for automation or persistence.
- **Markdown** – human-readable pitch deck for shareable docs.

## Data Source
The tag catalog is embedded from `src/UiGameGenerator/Data/tags.json` at build time. Drop an external `tags.json` beside the executable to override it without recompiling.
