# Contributing

Thanks for contributing to sports-mcp.

## Development setup

1. Install the [.NET 11 SDK](https://dotnet.microsoft.com/download) or later.
2. Copy the example configuration so the server can run locally:

   ```bash
   cp appsettings.example.json appsettings.json
   ```

   On Windows PowerShell, use `Copy-Item appsettings.example.json appsettings.json` instead. `appsettings.json` is gitignored; do not commit it.

## Build and test

CI runs this exact sequence, and pull requests are expected to pass it:

```bash
dotnet restore
dotnet build --no-restore --configuration Release
dotnet test --no-build --configuration Release --verbosity normal
```

To run a focused test class while developing:

```bash
dotnet test sports-mcp.Tests/sports-mcp.Tests.csproj --filter "FullyQualifiedName~SportsScoreboardToolTests"
```

## What to know before changing code

- `stdout` is reserved for MCP protocol messages. Never use `Console.WriteLine` for diagnostics; keep logging on stderr.
- The ESPN API is undocumented. Keep parsing defensive (missing properties, nulls, alternate value types, empty arrays, sport-specific shapes) and add a regression test for every newly discovered response variation.
- Tool methods return serialized JSON strings. Preserve the established success and error response contracts.
- Add or update tests for every behavioral change. Unit tests must not call the live ESPN API.
- Update `README.md` when tools, supported sports or leagues, configuration, response contracts, or development commands change.

See [AGENTS.md](AGENTS.md) for the full contributor guidance, including the repository map and coding conventions.

## Pull requests

External pull requests require approval from [@justinmstuart](https://github.com/justinmstuart) before merge. Reference the relevant GitHub issue in your pull request, and use concise conventional commit messages such as `fix: handle missing scoreboard fields`.
