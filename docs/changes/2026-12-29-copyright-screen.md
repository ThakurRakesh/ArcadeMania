# 2026-12-29: Copyright screen and Docker support (1.0.1, build 2)

## Change

- New copyright and use screen, written for ArcadeMania's features. It shows at first start, before the PLAY screen, until the person presses **Accept** for the current notice version.
- **Accept** shows a loader, saves the accepted version in the app's own storage (`copyright_accepted_version`), then opens the app. **Exit** closes the app. The phone Back button stays on the screen.
- The notice text and the "must show?" rule are in a plain class (`CopyrightNotice`) with no UI types, so unit tests check them.
- Docker: `compose.yaml` and `.dockerignore` added for the existing multi-stage `Dockerfile`.

```mermaid
flowchart TD
  S[App start: CreateWindow] --> R[Read accepted version]
  R --> M{CopyrightNotice.MustShow}
  M -- yes --> C[CopyrightPage]
  C -- Accept --> L[Loader + save version] --> H[the PLAY screen]
  C -- Exit --> X[Close the app]
  C -- Back --> C
  M -- no --> H
```

## Code changes

| File | Change |
|---|---|
| `src/ArcadeMania.Core/Legal/CopyrightNotice.cs` | New. Version, PreferenceKey, Owner, Points, MustShow(int), FullText(). |
| `src/ArcadeMania.App/Pages/CopyrightPage.cs` | New. Built on BasePage: themed cards, Exit and Accept with hand cursor and controller focus, loader, phone and controller Back ignored. |
| `src/ArcadeMania.App/App.cs` | CreateWindow shows the copyright screen first when MustShow is true. New BuildRoot(). |
| `tests/ArcadeMania.Tests/CopyrightNoticeTests.cs` | New. 6 tests. |
| `compose.yaml, .dockerignore` | New. Compose service "ci" for the existing Dockerfile; smaller build context. |
| `README.md` | What's new, Changelog, Docker and Tests sections updated. |
| `src/ArcadeMania.App/ArcadeMania.App.csproj` | Version 1.0.0 → 1.0.1, build 1 → 2. |

## Impact

- After the update, the copyright screen shows once. After Accept it does not show again until `CopyrightNotice.Version` goes up.
- No change to the application id, package name or signing.

## Tests

- Before: 110 passed, 0 failed (`dotnet test tests/ArcadeMania.Tests`).
- After: 116 passed, 0 failed (6 new copyright tests: shows when nothing accepted, hides after the current version, shows again on a higher version, owner line, third-party licences line, no company branding).
- The new page and the start-up change were compile-checked in a scratch `net10.0` project with `Microsoft.Maui.Controls`. The Android and Windows builds were not run here; build them in Visual Studio.
- The Docker image was not built here (no Docker daemon in the build workspace).

## Solution

One rule (`CopyrightNotice.MustShow`) decides when the screen shows. The app start and the tests use the same rule, so a new notice version shows the screen again with no other change.
