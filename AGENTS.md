# Repository Guidelines

## Project Structure & Module Organization
- `src/UiGameGenerator` holds the console app entry point, tag loaders, generator logic, and console UI (`Program.cs`, `Services/`, `Ui/`).
- `tests/UiGameGenerator.Tests` contains the xUnit regression suite.
- `docs/` stores the feature spec and layout guide; `samples/` has example exports; `build.sh` / `build.cmd` wrap the standard build.
- Generated artifacts are expected under `artifacts/`; keep commits focused on sources, not outputs.

## Build, Test, and Development Commands
- `dotnet restore UiGameGenerator.sln` initializes NuGet dependencies.
- `dotnet build UiGameGenerator.sln -c Release` compiles everything into `artifacts/`.
- `dotnet test UiGameGenerator.sln` runs the xUnit suite; add `-c Release --no-build` when chaining after `build`.
- `dotnet run --project src/UiGameGenerator -- --seed 42` exercises the console UI with deterministic output. Pass `--export path --markdown` to preview exports.

## Coding Style & Naming Conventions
- C# files use 4-space indentation, UTF-8 encoding, and braces on new lines (see `.editorconfig`); target `net9.0`.
- Namespace root is `UiGameGenerator`; align folders with namespaces (`Services`, `Models`, etc.).
- Favor small, descriptive methods and immutable records where practical; randomization logic lives in `Services/`.
- JSON/Markdown samples should stay readable with lowercase-kebab file names (e.g., `concept-20240101.md`).

## Testing Guidelines
- Tests use xUnit (`[Fact]`, `[Theory]`). Place fixtures in `tests/UiGameGenerator.Tests`.
- Name files `{Class}Tests.cs` and mimic the namespace under test.
- Cover bucket-count rules, deterministic generation, and exporter behavior. Add data-driven tests when introducing new generators or parsers.
- Run `dotnet test` before pushing; CI expects all tests to pass without relying on external services.

## Commit & Pull Request Guidelines
- Write commits in imperative mood: “Add concept exporter markdown,” “Fix catalog loader path lookup.”
- Squash incidental build artifacts before opening a PR; only include source, docs, or sample updates relevant to the change.
- PR descriptions should summarize the scenario, list validation commands (e.g., `dotnet test`), and link any tracked issues. Include sample console output or export snippets when UI/formatting changes are involved.
