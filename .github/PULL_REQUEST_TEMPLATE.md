## Summary

<!-- What changed and why. Reference the issue with "Closes #N" when one exists. -->

## Testing

<!-- How you verified the change. CI runs the required sequence:

dotnet restore
dotnet build --no-restore --configuration Release
dotnet test --no-build --configuration Release --verbosity normal

-->

## Checklist

- [ ] The change stays focused on the issue it resolves.
- [ ] Tests were added or updated for any behavioral change.
- [ ] README was updated if tools, supported sports or leagues, configuration, response contracts, or development commands changed.
- [ ] Nothing in server code writes to stdout (stdout is reserved for MCP protocol messages).
- [ ] No local artifacts are committed (`appsettings.json`, `bin/`, `obj/`, test results, sample response dumps).
