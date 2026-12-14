# AGENTS.md

## Commands

- `dotnet build` is the lint: analyzers run in the build and warnings are errors. Projects multi-target `net10.0;net11.0` (with `runtime-async=on` on `net11.0`).
- `dotnet test` runs the suite. Filter with `--treenode-filter` (not `--filter`), e.g. `dotnet test --treenode-filter "/*/*/BinaryManagerTests/*"`.
- Running locally and packing for NuGet: see [DEVELOPMENT.md](DEVELOPMENT.md).

## Conventions

- CLI commands (`build`, `watch`, `clean`) are wired with `ConsoleAppFramework`. Keep [README.md](README.md) in sync when changing commands or options.
- Route file I/O through `TestableIO.System.IO.Abstractions` (`IFileSystem`) and HTTP through `IHttpClientFactory`.
- Keep types `internal` unless needed externally (`InternalsVisibleTo` exposes internals to `AustinS.TailwindCssTool.Tests.Unit`).

## Tests

- TUnit on Microsoft.Testing.Platform with `await Assert.That(...)`, `TUnit.Mocks` (`IFoo.Mock()`), `TUnit.Mocks.Http` (`Mock.HttpHandler()`), and `MockFileSystem`.
- Prefer `IsEquivalentTo(...)` for collections and whole-object comparisons—for top-level collections, pass `CollectionOrdering.Matching` when order matters (`IsEquivalentTo` ignores order by default; whole-object `IsEquivalentTo` compares nested collections in order). Keep direct property assertions when checking a subset of an object's fields.
- Use `// Arrange` / `// Act` / `// Assert` and keep the class under test in `_sut`.
- Keep test classes `internal` and test methods `public`. Take a `CancellationToken cancellationToken` parameter and pass it to cancellable APIs.
