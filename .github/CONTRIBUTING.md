# Contributing Guidelines

Contributions to this package are most welcome! 

There is a test site in the solution to make working with this repository easier.
It is configured to do an unattended install, check `appSettings.json` for the login details.
## Running the tests

```
# server
dotnet test test/HCS.UmbCustomHeader.Tests

# client (nav model has a 100% coverage threshold)
cd src/HCS.UmbCustomHeader/Client && npm ci && npm run test:coverage && npm run build

# end to end: start the test site first
cd src/HCS.UmbCustomHeader.TestSite
ASPNETCORE_ENVIRONMENT=Development ASPNETCORE_URLS=https://localhost:44301 dotnet run --no-launch-profile
cd test/e2e && npm ci && npx playwright install chromium && npx playwright test --project=grouped-nav
```

To check the fallbacks, restart the site with `HCS__UmbCustomHeader__Enabled=false` (or `HCS__UmbCustomHeader__Groups__0__Label=""` for invalid config) and run
`GN_SCENARIO=disabled npx playwright test --project=scenario`.

## Branches and versions

There is no `main` branch. Each supported Umbraco major has its own branch, and each branch
owns one major version of the package:

| Branch | Umbraco | Package versions |
|---|---|---|
| `dev/umb17` (default) | 17 | 1.x |
| `dev/umb19` | 19 | 2.x |

Open your pull request against the branch for the Umbraco version you are changing. A fix
that applies to both goes to each branch in its own pull request.

## Pull requests

The `dev/umb*` branches are protected: changes go in through a pull request, are squash-merged,
and need the `ci-ok` check (all CI jobs) to pass.

## Releases

A release is a GitHub Release whose tag is the package version (`1.2.0`, or `2.0.0-beta.1` with
the Release marked as a prerelease), created on the matching branch. Publishing the Release
builds the package, pushes it to NuGet and attaches it to the Release. The workflow refuses a
version whose major doesn't match the branch.
