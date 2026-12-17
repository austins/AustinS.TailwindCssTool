# Development

- Run command locally: `dotnet run --project ./src/AustinS.TailwindCssTool --framework net11.0 -- [command]`
- Pack for NuGet: `dotnet pack ./src/AustinS.TailwindCssTool -c Release /p:Version=X.Y.Z`
- Publish to NuGet: publish a GitHub release. The workflow strips an optional leading `v` and validates the tag before running tests. For example, `v2.1.0-preview` and `2.1.0-preview` both publish NuGet version `2.1.0-preview`.
