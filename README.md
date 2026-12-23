# Sports MCP Server

[![CI](https://github.com/justinmstuart/sports-mcp/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/justinmstuart/sports-mcp/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/sports-mcp)](https://www.nuget.org/packages/sports-mcp)

> **Ask your AI for last night's scores.**

A Model Context Protocol (MCP) server that provides real-time sports scores, schedules, and game information from ESPN's sports API. This server enables AI assistants to answer questions about game results, schedules, team performance, and sports outcomes across professional and college leagues.

## Table of Contents

- [Features](#features)
- [Important Notice](#️-important-notice)
- [Demo](#demo)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Usage](#usage)
- [Available Tools](#available-tools)
- [Supported Sports \& Leagues](#supported-sports--leagues)
- [Configuration](#configuration)
- [Development](#development)
- [Response Format](#response-format)
- [Troubleshooting](#troubleshooting)
- [Data Source](#data-source)
- [License](#license)
- [Contributing](#contributing)
- [Acknowledgments](#acknowledgments)

## Features

- 🏀 **Live Scores & Results**: Get real-time scores and final results for games
- 📅 **Schedule Information**: View upcoming games and past game results
- 🏆 **Comprehensive League Coverage**: Support for 23 professional and college leagues
- 📊 **Detailed Game Data**: Team stats, venue information, broadcast details, and more
- 🔧 **MCP Compatible**: Works with any MCP-compatible AI assistant

## ⚠️ Important Notice

**This project relies on ESPN's undocumented API.** The ESPN API used by this server is not officially documented or supported by ESPN. As such:

- The API may change without notice, potentially breaking functionality
- The API could become inaccessible or restricted at any time
- There are no guarantees of service availability or data accuracy
- Use this project at your own risk for non-commercial purposes

This is an unofficial tool built for educational and personal use.

## Demo

<img src="docs/demo.png" alt="Terminal demo: an MCP client asks 'What were the NBA scores last night?' and the get_scoreboard tool returns trimmed results, including the Wizards at Celtics and Clippers at Hornets final scores." width="720">

*Terminal demo using real `get_scoreboard` output (default summary detail) from the MCP server, formatted and trimmed for readability. The tool itself returns compact JSON.*

## Prerequisites

- MCP-compatible client (e.g., Claude Desktop, Cline, etc.)
- **For installing as a .NET tool (NuGet):** [.NET 11 SDK](https://dotnet.microsoft.com/download) or later (the tool is framework-dependent)
- **For prebuilt downloads (Windows and Linux):** no .NET runtime required (releases are published as self-contained builds)
- **For building from source:** [.NET 11 SDK](https://dotnet.microsoft.com/download) or later. macOS users also build the server this way; see [Build your own executable on macOS](#build-your-own-executable-on-macos).

## Installation

### Option A: Install as a .NET tool (recommended)

If you have the .NET 11 SDK (or later), this is a one-line install:

```bash
dotnet tool install --global sports-mcp
```

This puts a `sports-mcp` command on your PATH (restart your terminal if it was open during the install). The tool is framework-dependent and runs on the .NET 11 runtime. No configuration is required: the default ESPN endpoint is built in, and you can override it later with the `SportsApi__BaseUrl` environment variable.

Update the tool with `dotnet tool update --global sports-mcp`, or remove it with `dotnet tool uninstall --global sports-mcp`.

Then configure your MCP client to run the `sports-mcp` command (see [Configure your MCP client](#configure-your-mcp-client)).

### Option B: Download a prebuilt build

Prebuilt builds are published for Windows and Linux. On macOS, [build your own executable](#build-your-own-executable-on-macos) instead.

1. Download the latest build for your platform from the [GitHub Releases](https://github.com/justinmstuart/sports-mcp/releases) page (or from a manual run of the **Build Release** workflow in GitHub Actions).
   - Windows (x64): `sports-mcp-win-x64.zip`
   - Windows (ARM64): `sports-mcp-win-arm64.zip`
   - Linux (x64): `sports-mcp-linux-x64.zip`
   - Linux (ARM64): `sports-mcp-linux-arm64.zip`
2. Extract the archive to a folder you want to keep the server in (for example `C:\Tools\sports-mcp\` or `~/tools/sports-mcp/`).
3. The extracted folder contains the `sports-mcp` executable. No configuration file is needed: the default ESPN endpoint is built in.
4. (Optional) To point the server at a different ESPN API base URL, create `appsettings.json` next to the executable with:

```json
{
  "SportsApi": {
    "BaseUrl": "https://site.api.espn.com/apis/site/v2/"
  }
}
```

The nested setting is `SportsApi:BaseUrl`; the equivalent environment variable is `SportsApi__BaseUrl`. Keep the trailing `/` on the base URL so relative API paths resolve correctly.

5. Configure your MCP client to run the downloaded executable (see [Configure your MCP client](#configure-your-mcp-client)).

On Linux, you may need to make the binary executable after extracting:

```bash
chmod +x ./sports-mcp
```

### Option C: Build from source

#### 1. Clone and Build

```bash
git clone https://github.com/justinmstuart/sports-mcp.git
cd sports-mcp
dotnet build
```

#### 2. Configure Settings

Copy the example configuration. It already contains the ESPN scoreboard endpoint:

```bash
cp appsettings.example.json appsettings.json
```

`appsettings.json` should match this exactly:

```json
{
  "SportsApi": {
    "BaseUrl": "https://site.api.espn.com/apis/site/v2/"
  }
}
```

The nested setting is `SportsApi:BaseUrl`; the equivalent environment variable is `SportsApi__BaseUrl`. Keep the trailing `/` on the base URL so relative API paths resolve correctly.

#### 3. Configure Your MCP Client

Add the server to your MCP client configuration. For Claude Desktop, edit `claude_desktop_config.json` in the location for your OS:

| OS | Config file |
| --- | --- |
| Windows | `%APPDATA%\Claude\claude_desktop_config.json` |
| macOS | `~/Library/Application Support/Claude/claude_desktop_config.json` |
| Linux | `~/.config/Claude/claude_desktop_config.json` |

You can also open it from Claude Desktop via **Settings > Developer > Edit Config**.

### Build your own executable on macOS

There are no prebuilt downloads for macOS. The release workflow used to build them, but its macOS jobs never got a runner: GitHub-hosted macOS runners have been in short supply, and a job that waits about 15 minutes for one is cancelled automatically. A release is only published once every build job succeeds, so these jobs blocked the whole release and were removed from the workflow.

Building the server on a Mac takes one `dotnet publish` command and produces the same kind of self-contained executable as the prebuilt downloads.

1. Install the [.NET 11 SDK](https://dotnet.microsoft.com/download) or later.

2. Clone the repository and publish the executable. Use `-r osx-arm64` on Apple Silicon Macs or `-r osx-x64` on Intel Macs:

   ```bash
   git clone https://github.com/justinmstuart/sports-mcp.git
   cd sports-mcp
   dotnet publish sports-mcp.csproj -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true -o publish
   ```

3. The `publish` folder now contains the `sports-mcp` executable and `appsettings.json`. The executable is self-contained, so the .NET SDK is only needed for the build step above.

4. Point your MCP client at that executable (see [Configure your MCP client](#configure-your-mcp-client)).

You can also run straight from the source checkout with `dotnet run --project ...`, as described under Option C.

### Configure your MCP client

Use an absolute path to the executable or project. With an absolute path, the client can start the server regardless of its own working directory. The .NET global tool is the exception: after `dotnet tool install`, the `sports-mcp` command is on your PATH and works from any working directory.

#### Using the .NET global tool (NuGet install)

Works the same on Windows, macOS, and Linux:

```json
{
  "mcpServers": {
    "sports": {
      "command": "sports-mcp",
      "args": []
    }
  }
}
```

#### Using a built executable

This applies to a prebuilt download and to an executable you built yourself.

**Windows** example:

```json
{
  "mcpServers": {
    "sports": {
      "command": "C:\\Tools\\sports-mcp\\sports-mcp.exe",
      "args": []
    }
  }
}
```

**Linux** example:

```json
{
  "mcpServers": {
    "sports": {
      "command": "/home/you/tools/sports-mcp/sports-mcp",
      "args": []
    }
  }
}
```

**macOS** example (an executable you built yourself; see [Build your own executable on macOS](#build-your-own-executable-on-macos)):

```json
{
  "mcpServers": {
    "sports": {
      "command": "/Users/you/dev/sports-mcp/publish/sports-mcp",
      "args": []
    }
  }
}
```

#### Using `dotnet run` (source checkout)

**Windows** example:

```json
{
  "mcpServers": {
    "sports": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "C:\\Users\\you\\dev\\sports-mcp\\sports-mcp.csproj"
      ]
    }
  }
}
```

**macOS / Linux** example (use `/Users/you/...` on macOS and `/home/you/...` on Linux):

```json
{
  "mcpServers": {
    "sports": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/home/you/dev/sports-mcp/sports-mcp.csproj"
      ]
    }
  }
}
```

Restart your MCP client after updating the configuration.
## Usage

Once configured, you can ask your AI assistant natural language questions about sports:

- "What were the NBA scores yesterday?"
- "Show me today's NFL games"
- "Who won the Lakers game last night?"
- "What's the schedule for Premier League this weekend?"
- "Give me the scores for all NBA games on January 25, 2026"

### Example prompts and output

`get_scoreboard` returns compact JSON to keep tool results small for the model. The examples below are pretty-printed and trimmed for readability.

**Prompt:** "What were the NBA scores last night?"

Trimmed `get_scoreboard` result:

```json
{
  "Events": [
    {
      "ShortName": "WSH @ BOS",
      "Status": { "Type": { "State": "post", "Detail": "Final" } },
      "Competitors": [
        { "HomeAway": "home", "Winner": true, "Team": { "DisplayName": "Boston Celtics", "Abbreviation": "BOS" }, "Score": "119" },
        { "HomeAway": "away", "Team": { "DisplayName": "Washington Wizards", "Abbreviation": "WSH" }, "Score": "114" }
      ]
    },
    {
      "ShortName": "LAC @ CHA",
      "Status": { "Type": { "State": "post", "Detail": "Final" } },
      "Competitors": [
        { "HomeAway": "home", "Winner": true, "Team": { "DisplayName": "Charlotte Hornets", "Abbreviation": "CHA" }, "Score": "109" },
        { "HomeAway": "away", "Team": { "DisplayName": "LA Clippers", "Abbreviation": "LAC" }, "Score": "86" }
      ]
    }
  ],
  "League": { "Name": "National Basketball Association", "Abbreviation": "NBA" }
}
```

**Prompt:** "Who won the Jaguars game on December 14?"

```json
{
  "Events": [
    {
      "ShortName": "PIT @ JAX",
      "Status": { "Type": { "State": "post", "Detail": "Final" } },
      "Competitors": [
        { "HomeAway": "home", "Winner": true, "Team": { "DisplayName": "Jacksonville Jaguars", "Abbreviation": "JAX" }, "Score": "27" },
        { "HomeAway": "away", "Team": { "DisplayName": "Pittsburgh Steelers", "Abbreviation": "PIT" }, "Score": "9" }
      ]
    }
  ],
  "League": { "Name": "National Football League", "Abbreviation": "NFL" }
}
```

**Prompt:** "What's on the Premier League schedule?"

```json
{
  "Events": [
    {
      "ShortName": "NEW @ BRE",
      "Status": { "Type": { "State": "pre", "Detail": "Sat, December 19th at 7:30 AM EST" } }
    }
  ],
  "League": { "Name": "English Premier League", "Abbreviation": "Premier League" }
}
```

## Available Tools

### GetScoreboard

Retrieves sports scores, schedules, and game information.

**Parameters:**

- `sport` (required): The sport type. Allowed values (case-insensitive): Football, Basketball, Baseball, Soccer, Hockey, Golf, Racing, Tennis
- `league` (required): The specific league or competition. Allowed values (case-insensitive): NFL, CollegeFootball, NBA, WNBA, MenCollegeBasketball, WomenCollegeBasketball, MLB, MenCollegeBaseball, EPL, MLS, UEFAEuropaLeague, UEFAChampionsLeague, NHL, MenCollegeHockey, WomenCollegeHockey, PGA, LPGA, EuropeanTour, NASCAR, IndyCar, F1, ATP, WTA. The league must belong to the requested sport.
- `date` (optional): The date for results or schedule, as `YYYYMMDD` (e.g. `20260125`) or an ISO 8601 date (e.g. `2026-01-25`). Defaults to current date if omitted or empty.
- `detail` (optional): How much of the response to return. Allowed values (case-insensitive): `Summary` (the default) covers questions like "who won", "what's the score", and "when is the next game". `Full` also returns ESPN ids, the season, team logos and colors, and the full set of status codes.

**Returns:**

Compact JSON with null and default values omitted (see [Response Format](#response-format)):

- `Events`: one entry per game with the match-up, date, status, competitors (team, score, winner, home or away, records), and venue
- `League`: the league name and abbreviation
- An `error` object instead of a scoreboard when an argument is invalid, the ESPN request fails, or the request times out. Argument errors name the offending parameter, its value, and the allowed values, for example: `{"error":"Invalid value for 'sport': 'Cricket'. Allowed values (case-insensitive): Football, Basketball, Baseball, Soccer, Hockey, Golf, Racing, Tennis."}`

## Supported Sports & Leagues

### 🏈 Football

- **NFL**: National Football League
- **CollegeFootball**: NCAA College Football

### 🏀 Basketball

- **NBA**: National Basketball Association
- **WNBA**: Women's National Basketball Association
- **MenCollegeBasketball**: NCAA Men's College Basketball
- **WomenCollegeBasketball**: NCAA Women's College Basketball

### ⚾ Baseball

- **MLB**: Major League Baseball
- **MenCollegeBaseball**: NCAA Men's College Baseball

### ⚽ Soccer

- **EPL**: English Premier League
- **MLS**: Major League Soccer
- **UEFAChampionsLeague**: UEFA Champions League
- **UEFAEuropaLeague**: UEFA Europa League

### 🏒 Hockey

- **NHL**: National Hockey League
- **MenCollegeHockey**: NCAA Men's College Hockey
- **WomenCollegeHockey**: NCAA Women's College Hockey

### 🎾 Tennis

- **ATP**: Association of Tennis Professionals
- **WTA**: Women's Tennis Association

### ⛳ Golf

- **PGA**: PGA Tour
- **LPGA**: LPGA Tour
- **EuropeanTour**: DP World Tour (European Tour)

### 🏎️ Racing

- **NASCAR**: NASCAR Cup Series
- **IndyCar**: IndyCar Series
- **F1**: Formula 1

## Configuration

No configuration is required. The server has the default ESPN endpoint built in (`https://site.api.espn.com/apis/site/v2/`). Use one of the following only if you need to override it.

### Using appsettings.json

```json
{
  "SportsApi": {
    "BaseUrl": "https://site.api.espn.com/apis/site/v2/"
  }
}
```

### Using Environment Variables

You can override the configuration using environment variables:

**Windows (PowerShell):**

```powershell
$env:SportsApi__BaseUrl="https://site.api.espn.com/apis/site/v2/"
```

**Windows (Command Prompt):**

```cmd
set SportsApi__BaseUrl=https://site.api.espn.com/apis/site/v2/
```

**Linux/macOS:**

```bash
export SportsApi__BaseUrl="https://site.api.espn.com/apis/site/v2/"
```

## Development

### Building

```bash
dotnet build
```

### Running Locally

```bash
dotnet run
```

### Packing the .NET Tool

The NuGet package is built and published by the **Publish NuGet tool** workflow whenever a `v*` tag is pushed. Publishing uses NuGet **Trusted Publishing** (GitHub Actions OIDC): the workflow exchanges a short-lived GitHub token for a temporary NuGet API key, so no NuGet secret is stored in the repository. The matching nuget.org policy is recorded in [`.github/repository-metadata.md`](.github/repository-metadata.md).

To publish an already-tagged version from `main` without cutting a new tag, run the workflow manually with `publish_version` set:

```bash
gh workflow run nuget.yml --ref main -f publish_version=1.0.1
```

To build the same package locally:

```bash
dotnet pack sports-mcp.csproj -c Release -o dist
```

### Testing

The project includes a comprehensive unit test suite in the `sports-mcp.Tests` project. Tests are written using [xUnit](https://xunit.net/) and cover all major components of the server.

#### Running Tests

```bash
dotnet test
```

To run with detailed output:

```bash
dotnet test --verbosity normal
```

#### Test Coverage

The test suite covers:

- **Configuration options** (`Options/SportsApiOptionsTests.cs`): Pins the built-in default ESPN base URL and confirms an empty value fails validation.
- **Sports & League enums** (`Models/SportsExtensionsTests.cs`, `Models/LeaguesExtensionsTests.cs`): Verifies every `Sports` and `Leagues` enum value maps to the correct ESPN API path segment.
- **Scoreboard DTO parsing** (`Models/ScoreboardDtoTests.cs`): Validates JSON-to-DTO deserialization for all data classes including league info, game status, venue details, team competitors, game events, and full scoreboard responses. Edge cases such as missing optional fields, empty event lists, and international venues are tested.
- **Scoreboard detail level** (`Models/ScoreboardDetailTests.cs`): Pins the `Summary` and `Full` values that clients pass for the `detail` parameter, with `Summary` as the default.
- **HTTP client extension** (`Extensions/HttpClientExtTests.cs`): Tests successful JSON document retrieval, HTTP error propagation, request URI construction, and cancellation.
- **GetScoreboard tool** (`Tools/SportsScoreboardToolTests.cs`): End-to-end tests using a mock HTTP handler that verify the correct URL is built from sport, league, and date parameters; that valid responses are deserialized and serialized as compact JSON with the fields for the requested `detail` level; that cancelled requests stop waiting; and that HTTP timeouts, HTTP errors, or deserialization errors produce a well-formed error JSON response.

#### Testing Approach

The server communicates over stdio using the MCP protocol, so its individual components are tested in isolation:

- **Static tool methods** (`SportsScoreboardTool.GetScoreboard`) accept `HttpClient` and `IOptions<SportsApiOptions>` as explicit parameters, making it straightforward to supply a test double without any DI container.
- **HTTP layer** is faked using a lightweight in-process `HttpMessageHandler` subclass. This avoids network calls and third-party mock libraries.
- **Configuration** is supplied via `Microsoft.Extensions.Options.Options.Create()`, keeping tests self-contained.
- **Internal types** (e.g., `HttpClientExt`) are exposed to the test project through `[InternalsVisibleTo("sports-mcp.Tests")]` in the main project.

#### Project Structure

```
sports-mcp.Tests/
├── Extensions/
│   └── HttpClientExtTests.cs   # HTTP client extension tests
├── Models/
│   ├── LeaguesExtensionsTests.cs  # League enum mapping tests
│   ├── ScoreboardDetailTests.cs   # ScoreboardDetail enum tests
│   ├── ScoreboardDtoTests.cs      # DTO JSON parsing tests
│   └── SportsExtensionsTests.cs   # Sport enum mapping tests
├── Options/
│   └── SportsApiOptionsTests.cs   # Configuration default tests
└── Tools/
    └── SportsScoreboardToolTests.cs  # GetScoreboard tool tests
```

### Project Structure

```
sports-mcp/
├── Extensions/          # HTTP client extensions
├── Models/             # Data models and enums
│   ├── Sports.cs       # Sport type enums
│   ├── Leagues.cs      # League enums
│   ├── ScoreboardDetail.cs # Detail levels for the scoreboard response
│   └── ScoreboardDto.cs    # Response DTOs
├── Options/            # Configuration options
├── Tools/              # MCP tool implementations
│   ├── ScoreboardJson.cs     # Tool result serialization
│   └── SportsScoreboardTool.cs
├── Program.cs          # Application entry point
└── appsettings.example.json # Example configuration (copy to appsettings.json)
```

`appsettings.json` is created locally from `appsettings.example.json` and is gitignored.

## Response Format

`get_scoreboard` returns compact JSON with null and default values omitted. Fields that are missing, `null`, `false`, or `0` are left out. The default `Summary` detail level is shaped for score and schedule questions (shown here pretty-printed):

```json
{
  "Events": [
    {
      "ShortName": "WSH @ BOS",
      "Date": "2026-12-17T00:00:00Z",
      "Competitors": [
        {
          "HomeAway": "home",
          "Winner": true,
          "Team": { "DisplayName": "Boston Celtics", "Abbreviation": "BOS" },
          "Score": "119",
          "Records": [
            { "Type": "total", "Summary": "19-8" },
            { "Type": "home", "Summary": "9-2" },
            { "Type": "road", "Summary": "10-6" }
          ]
        },
        {
          "HomeAway": "away",
          "Team": { "DisplayName": "Washington Wizards", "Abbreviation": "WSH" },
          "Score": "114",
          "Records": [
            { "Type": "total", "Summary": "9-18" },
            { "Type": "home", "Summary": "4-8" },
            { "Type": "road", "Summary": "5-10" }
          ]
        }
      ],
      "Status": {
        "DisplayClock": "12:00",
        "Period": 4,
        "Type": { "State": "post", "Completed": true, "Detail": "Final" }
      },
      "Venue": {
        "FullName": "TD Garden",
        "Address": { "City": "Boston", "State": "MA" }
      }
    }
  ],
  "League": { "Name": "National Basketball Association", "Abbreviation": "NBA" }
}
```

Football events also include the week, for example `"Week": { "Number": 14 }`.

For individual sports (`PGA`, `LPGA`, `EuropeanTour`, `NASCAR`, `IndyCar`, `F1`), ESPN sends each competitor as an athlete rather than a team. The athlete's name is mapped into the same `Team` fields, so a golf leaderboard reads for example `"Team": { "DisplayName": "Rico Hoey", "Abbreviation": "R. Hoey" }, "Score": "-14"`.

Events with multiple competitions or sessions (such as F1 practice sessions), grouped matches, or a single session-specific competition type also include a `Competitions` list. Each entry carries its own `Type` (for example `"Abbreviation": "FP1"`), `Status`, `Venue`, `Date`, and `Competitors`, so athletes are scoped to the session they played. Single generic `STD` competitions omit the duplicate list because the event already exposes their status, venue, and competitors. The event's `Competitors` list still flattens every competition for backwards compatibility.

Tennis (`ATP`, `WTA`) groups its matches differently: ESPN nests them under `groupings` instead of the event's `competitions`. Each match is also preserved in `Competitions`; all matches are flattened into the event's `Competitors` list — each pair of adjacent entries is one match, so a completed round reads as a list of players with `Winner` flags and names in the `Team` fields.

With `detail=Full`, the same structure also includes:

- Event: `Id`, `Name` (the long form of `ShortName`), and `Season` (`Year`, `Type`, `Slug`)
- Competition: `Id` and the competition type's `Id`
- Competitor and team: ESPN `Id`s, plus the team `Logo` URL and `Color`
- Status: `Clock` (seconds remaining) and the full `Type` codes (`Id`, `Name`, `Description`, `ShortDetail`)
- Records: `Name`
- League and venue: ESPN `Id`s, and the league `Slug`

## Troubleshooting

### "Failed to parse scoreboard data" Error

This error can occur if the API response structure changes or contains unexpected data. The most recent fix handles cases where scheduled games don't have a `winner` property yet.

### Server Not Appearing in MCP Client

1. Verify the path in your MCP client configuration is correct
2. Ensure .NET 11 SDK is installed and in your PATH
3. If you override the default endpoint, check that `appsettings.json` or `SportsApi__BaseUrl` is set correctly (no configuration file is required otherwise)
4. Restart your MCP client after configuration changes
5. Check client logs for startup errors

### API Timeout or Connection Issues

- Verify internet connectivity
- Check if ESPN API endpoint is accessible: `https://site.api.espn.com/apis/site/v2/`
- Ensure no firewall is blocking the connection
- Requests to ESPN time out after 15 seconds and return `{"error":"Request to ESPN timed out","url":"..."}`

## Data Source

This server retrieves data from ESPN's public sports API endpoints. The data is provided as-is from ESPN's services.

## License

This project is licensed under the [MIT License](LICENSE).

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests. See [CONTRIBUTING.md](CONTRIBUTING.md) for development setup, testing expectations, and the pull request checklist, and [SECURITY.md](SECURITY.md) for how to report security problems privately.

## Acknowledgments

- Built using the [Model Context Protocol](https://modelcontextprotocol.io)
- Sports data provided by [ESPN API](https://www.espn.com)
