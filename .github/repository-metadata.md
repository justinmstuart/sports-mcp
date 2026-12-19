# Repository metadata

This file records the repo "About" metadata used for the Tiny Tool Town submission. GitHub repository settings are not stored in git, so this file is the tracked source of truth and can be used to reapply them.

## About

- **Description:** MCP server that lets AI assistants fetch live sports scores, schedules, and results from ESPN.
- **Homepage:** Intentionally empty. Set this later if a Tiny Tool Town listing or project site is published.
- **License:** MIT (detected by GitHub from `LICENSE`).

## Topics

- `mcp`
- `model-context-protocol`
- `sports`
- `espn`
- `dotnet`
- `csharp`
- `scores`
- `ai`

## Social preview

The social preview card (issue #33) is tracked at [docs/social-preview.svg](../docs/social-preview.svg), since the uploaded image is a repository setting that is not stored in git. GitHub does not accept SVG directly: convert it to a 1280x640 PNG (open the SVG in a browser at full size and screenshot it, or use any SVG-to-PNG converter), then upload the PNG under **Settings → Social preview**.

## Reapply with GitHub CLI

```bash
gh repo edit justinmstuart/sports-mcp \
  --description "MCP server that lets AI assistants fetch live sports scores, schedules, and results from ESPN." \
  --add-topic mcp \
  --add-topic model-context-protocol \
  --add-topic sports \
  --add-topic espn \
  --add-topic dotnet \
  --add-topic csharp \
  --add-topic scores \
  --add-topic ai
```
