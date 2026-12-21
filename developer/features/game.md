# Feature: Game

This file gives the workflow for the Game feature.
The generator found this feature on branch `main` on 2026-12-21.
Update this file when you change the feature.

## Purpose

Runs one game. Vector rendering scales the 1600×900 world to the native pixel grid, so a 4K (3840×2160) display is rendered at full 4K, not upscaled.

Source: XML doc comment in `src/ArcadeMania.App/Pages/GamePage.cs`.

## Files

| Role | File |
|------|------|
| Screen / UI | `src/ArcadeMania.App/Pages/GamePage.cs` |
| Support code | `src/ArcadeMania.Core/Catalog/GameCatalog.cs` |
| Support code | `src/ArcadeMania.Core/Engine/Gamepad.cs` |
| Tests | `tests/ArcadeMania.Tests/StartupAndGameTests.cs` |

## Workflow

1. The user opens the screen and does an action.
2. The app shows a loader.
3. The result goes back to the caller.
4. The app removes the loader.
5. The screen shows the result or a clear error message.

```mermaid
flowchart LR
  U[User] --> UI[Screen / UI] --> Other[Support code]
```

## Change this feature

1. Read the files in the Files table.
2. Write a failing test for the new behavior.
3. Change the code. Keep the change small.
4. Run all tests.
5. Start the app and do the workflow above by hand.
6. Update this file, the README, and the `docs/` change log.

## Tests

- `tests/ArcadeMania.Tests/StartupAndGameTests.cs`

## Checklist

1. The feature does not crash on bad input.
2. Each screen has a Back button and a Home button.
3. A loader shows while a process runs.
4. Sensitive data is encrypted.
5. Tests pass.
