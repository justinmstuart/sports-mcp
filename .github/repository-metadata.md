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

The social preview card (issue #33) is tracked at [docs/social-preview.svg](../docs/social-preview.svg), since the uploaded image is a repository setting that is not stored in git. GitHub does not accept SVG directly: render it to a 1280x640 PNG (for example with headless Chrome: `chrome --headless --window-size=1280,640 --screenshot=social-preview.png docs/social-preview.svg`), then upload the PNG under **Settings → Social preview**.

Keep all content within x=150..1130 of the 1280x640 canvas: GitHub's settings preview box is 516x320 (about 1.61:1) and center-crops a 2:1 image, hiding roughly x<124 and x>1156. The current PNG was generated and uploaded from this SVG on 2026-12-19.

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

## NuGet trusted publishing

The `sports-mcp` package is published with NuGet **Trusted Publishing** (GitHub Actions OIDC), so no NuGet API key is stored in the repository. [nuget.yml](workflows/nuget.yml) requests a short-lived GitHub OIDC token (`id-token: write`), exchanges it for a temporary NuGet API key via `NuGet/login@v1`, and pushes the package. nuget.org settings are not stored in git, so the policy is recorded here.

Policy (nuget.org → **Trusted Publishing**, owner `justinmstuart`):

- **Policy name:** `sports-mcp GitHub Actions`
- **Package owner:** `justinmstuart`
- **Publisher:** GitHub Actions
- **Repository owner:** `justinmstuart`
- **Repository:** `sports-mcp`
- **Workflow file:** `nuget.yml` (file name only)
- **Environment:** empty
- **Scopes:** Push new packages and package versions
- **Glob patterns and packages:** `sports-mcp`

To recreate the policy: sign in at <https://www.nuget.org/account/trustedpublishing>, choose **Create**, and enter the values above. To publish an existing version from `main` without a new tag:

```bash
gh workflow run nuget.yml --ref main -f publish_version=1.0.1
```

## Branch protection

`main` requires the CI and owner-review checks before a pull request can merge. GitHub rulesets are not stored in git, so the definition lives in [rulesets/main-required-checks.json](rulesets/main-required-checks.json) as the tracked source of truth.

Required status checks (these are the workflow job names):

- `build-and-test` from [ci.yml](workflows/ci.yml)
- `owner-review-gate` from [require-owner-review.yml](workflows/require-owner-review.yml)

Reapply with GitHub CLI:

```bash
gh api -X POST repos/justinmstuart/sports-mcp/rulesets --input .github/rulesets/main-required-checks.json
```

Notes:

- `owner-review-gate` is required so external pull requests cannot merge until an approved review from `justinmstuart` exists. For the owner's own pull requests the check passes automatically.
- If a workflow job is renamed, update the ruleset contexts to match, or the renamed check will never satisfy the rule.
- Dependabot (`.github/dependabot.yml`) keeps GitHub Actions versions current so the required checks keep running on supported action versions.
