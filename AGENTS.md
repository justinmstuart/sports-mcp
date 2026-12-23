# AGENTS.md

## Project overview

Sports MCP is a C#/.NET 11 Model Context Protocol (MCP) server that retrieves sports scores, schedules, and game information from ESPN's undocumented scoreboard API. It communicates with MCP clients over stdio and exposes tools through the `ModelContextProtocol` package.

The ESPN API is unofficial and may change or become unavailable without notice. Treat its response schema and availability as unreliable, and preserve defensive parsing behavior.

## Repository map

- `Program.cs`: application startup, configuration validation, dependency injection, MCP stdio transport, tool discovery, and logging.
- `Tools/`: MCP tool implementations, request URL construction, and tool-facing JSON responses.
- `Models/`: sport and league enums, ESPN path mappings, scoreboard DTOs, and defensive JSON parsing.
- `Extensions/`: HTTP and JSON document helpers.
- `Options/`: strongly typed application configuration.
- `sports-mcp.Tests/`: xUnit tests, organized in folders mirroring the production code.
- `appsettings.example.json`: example local configuration.
- `example-data/`: sample ESPN responses for reference and test fixtures.
- `README.md`: human-facing installation, configuration, usage, and development documentation.
- `.github/workflows/ci.yml`: required restore, Release build, and test sequence.
- `.github/workflows/release.yml`: self-contained Windows and Linux release builds.
- `.github/ISSUE_TEMPLATE/` and `.github/PULL_REQUEST_TEMPLATE.md`: structured bug report, feature request, and pull request forms.
- `.github/dependabot.yml`: weekly NuGet and GitHub Actions dependency updates.
- `SECURITY.md`: supported versions and private vulnerability reporting policy.
- `CONTRIBUTING.md`: human-facing contribution guide.

## Setup and development commands

Use the .NET 11 SDK or later. Run commands from the repository root unless a command specifies another working directory.

For local execution, create the ignored `appsettings.json` from the example first:

```bash
cp appsettings.example.json appsettings.json
```

On Windows PowerShell, use `Copy-Item appsettings.example.json appsettings.json` instead.

Restore, build, and test with the same sequence used by CI:

```bash
dotnet restore
dotnet build --no-restore --configuration Release
dotnet test --no-build --configuration Release --verbosity normal
```

For shorter local iterations, `dotnet build` and `dotnet test` are also supported. To run a focused test class while developing:

```bash
dotnet test sports-mcp.Tests/sports-mcp.Tests.csproj --filter "FullyQualifiedName~SportsScoreboardToolTests"
```

Run the server locally with:

```bash
dotnet run --project sports-mcp.csproj
```

This starts a long-running stdio MCP server, not an interactive CLI. Use an MCP client or a controlled protocol smoke test to exercise it; do not treat a waiting stdio process as a hung build.

Configuration is read from `SportsApi:BaseUrl`. The equivalent environment variable is `SportsApi__BaseUrl`. Keep the trailing `/` on the base URL so relative ESPN paths resolve correctly. The application uses `AppContext.BaseDirectory` as its content root so it can find configuration when launched by an MCP client from another working directory.

## Coding conventions

- Follow `.editorconfig` and the style of the code being changed. C# uses four-space indentation, file-scoped namespaces, nullable reference types, and implicit usings. Avoid unrelated mass formatting or cleanup.
- Keep production changes focused and update corresponding tests and user-facing documentation in the same change.
- MCP tools use `[McpServerToolType]` and `[McpServerTool]` with assembly discovery in `Program.cs`. Preserve the existing static tool pattern unless a broader redesign is requested.
- Tool dependencies such as `HttpClient` and `IOptions<SportsApiOptions>` are method parameters supplied by dependency injection. Preserve this pattern so tools can be called directly in tests without a service container.
- Tool methods return serialized JSON strings. Preserve the established success and error response contracts unless the task intentionally changes the public tool behavior.
- Sport and league enum values map to ESPN path segments in `Models/Sports.cs` and `Models/Leagues.cs`. The tool lowercases those path segments and formats optional dates as `yyyyMMdd`.
- ESPN responses are parsed manually into DTOs. Preserve tolerance for missing properties, nulls, alternate JSON value types, empty arrays, and sport-specific response shapes. Add regression coverage when handling a newly discovered response variation.
- Update `README.md` when adding or changing tools, supported sports or leagues, configuration, response contracts, build requirements, or development commands.

## Testing guidance

- Tests use xUnit and live under `sports-mcp.Tests/`, with namespaces and folders mirroring the production components.
- Add or update tests for every behavioral change, including bug fixes and new enum mappings.
- Use lightweight in-process `HttpMessageHandler` fakes for HTTP tests. Unit tests must not call the live ESPN API or require network access.
- Use representative inline JSON or the checked-in `example-data/` responses. Cover realistic missing or optional fields and malformed responses where relevant.
- Enum mapping tests should cover every enum value. Tool tests should cover URL construction, optional date behavior, successful serialization, HTTP failures, and invalid JSON when those paths change.
- DTO tests should verify defaults and nullability as well as normal parsing. Do not make fields required merely because they are usually present in one league's response.
- Run the full CI command sequence before finishing code changes. If failures remain, identify whether they were introduced by the change or were pre-existing; do not hide unrelated failures with broad test skips.

## Runtime and repository safeguards

- Stdout is reserved for MCP protocol messages. Never use `Console.WriteLine` for diagnostics. Keep logging on stderr through the configured logger or `Console.Error`.
- Do not commit `appsettings.json`, `.env`, user secrets, credentials, `bin/`, `obj/`, test results, or other generated/local artifacts.
- Checked-in sample responses and `example-data/` are reference fixtures. Do not overwrite them with output from local debugging unless the task intentionally updates those fixtures.
- Avoid broad exception swallowing or silently returning incomplete sports data. Preserve useful JSON error responses and stderr diagnostics without writing to stdout.
- CI runs on Ubuntu with .NET 11. Release builds target Windows and Linux on x64 and ARM64; macOS users build from source using the README instructions. Change release workflows only when release behavior is part of the task.

## Adversarial review workflow

Self-review is not sufficient. Before finishing any change:

1. Run the relevant build and test commands.
2. Spawn one or more fresh adversarial reviewer subagent(s) with the diff, changed files, and issue context. Ask them to try to break the change: correctness bugs, security issues, edge cases, ESPN response-shape or parsing regressions, MCP stdout/protocol interference, stale enum/league mappings, MCP tool/documentation mismatches, workflow or release risks, and missing tests.
3. Address every finding, or explicitly document why a finding is not applicable or is out of scope.
4. Rerun the restore, Release build, and Release test sequence after making fixes.
5. Do not report the change as complete until the adversarial review is finished and its findings are resolved or documented.

## Contribution checklist

Before submitting a change:

1. Review the diff for unrelated edits, generated files, and local configuration.
2. Confirm documentation and tests reflect any changed behavior.
3. Run `dotnet restore`, the Release build, and the Release test sequence shown above.
4. Complete the adversarial review workflow above and address or document all findings.
5. Use concise conventional commit messages consistent with repository history, such as `docs: add agent instructions` or `fix: handle missing scoreboard fields`.
6. Reference the relevant GitHub issue in the pull request. External pull requests require approval from `@justinmstuart` under `.github/workflows/require-owner-review.yml`.
