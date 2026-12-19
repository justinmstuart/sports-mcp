# Security Policy

## Supported versions

sports-mcp is a small, actively developed tool. Security fixes land on `main` and ship with the next release.

| Version | Supported |
| --- | --- |
| Latest release | ✅ |
| `main` | ✅ |
| Older releases | ❌ |

## Reporting a vulnerability

Please do not open a public issue for security problems. Report privately through GitHub's **Report a vulnerability** form:

<https://github.com/justinmstuart/sports-mcp/security/advisories/new>

Include how you found the issue and, if you can, the exact tool call or configuration that triggers it. Expect a response within a few days.

## Scope notes

- The server talks only to ESPN's public scoreboard API over HTTPS and communicates with your MCP client over local stdio.
- It stores no credentials or user data. The only configuration is the ESPN base URL (`appsettings.json` or the `SportsApi__BaseUrl` environment variable).
