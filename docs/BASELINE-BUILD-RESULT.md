# First build baseline — 2026-12-19

## Initial result

The first GitHub Actions run successfully restored and built the legacy solution.

- Workflow run: [50484131166](https://github.com/gomespaulo2027-glitch/WebAppSGC/actions/runs/50484131166)
- Source branch: `modernization/phase-0-baseline`
- Source commit: `dbc4ed812f51d58c96ebc60434a975802bf2c033`
- Runner: GitHub-hosted `windows-2022`
- OS: Windows Server 2022, version 10.0.20348
- Runner image: `windows-2022`, version `20261213.394.1`
- Installed SDK: `2.1.818` (installation step succeeded)
- SDK actually selected by `dotnet --info`: `11.0.101`
- Restore: succeeded
- Build: succeeded
- Configuration: Release
- Errors: 0
- Warnings: 7
- Elapsed build time: 5.38 seconds

## Projects produced

- `SGC.ApplicationCore`
- `SGC.Infrastructure`
- `SCG.UI.Web`

All three assemblies were emitted under their respective `bin/Release/netcoreapp2.0` directories.

## Warnings requiring follow-up

- `NETSDK1138`: `netcoreapp2.0` is out of support.
- `NETSDK1059`: legacy SecretManager tooling reference is obsolete/redundant in the selected SDK.
- `NU1902`: `Microsoft.AspNetCore.All 2.0.5` has known moderate-severity advisories.
- `NU1903`: `Microsoft.NETCore.App 2.0.0` has a known high-severity advisory.
- The restore/build emitted seven warnings in total; the count is not a count of unique advisories.

## Important interpretation

The first successful build used SDK `11.0.101`, because that SDK was already present and selected by the runner. The separately installed SDK `2.1.818` was not selected by the CLI. This is why the workflow is being changed to pin SDK `11.0.101` explicitly with a root `global.json`.

## Repeatability verification

A second run using the pinned SDK is required before calling the baseline reproducible. The first run is evidence of compatibility under the runner's selected SDK, not yet the final pinned baseline.

## Test coverage

This workflow ran restore and build only. It did not run automated tests, database migrations, application startup, browser smoke tests, or security tests.
