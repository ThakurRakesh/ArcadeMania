# Coding Standards: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## Project settings

Projects with nullable reference types on: 4 of 4.

## Findings in this repository

| Check | Count | Example file |
|-------|-------|--------------|
| async void methods | 4 | `src/ArcadeMania.App/Pages/BasePage.cs` |
| Blocking on tasks (.Result / .Wait()) | 2 | `src/ArcadeMania.App/Services/AppServices.cs` |
| Empty catch blocks | 12 | `src/ArcadeMania.App/App.cs` |
| Catch all exceptions | 1 | `src/ArcadeMania.App/Pages/GamePage.cs` |
| TODO / FIXME / HACK comments | 0 | - |
| Console.WriteLine in app code | 1 | `tools/ArcadeMania.Shots/Program.cs` |
| Private fields without _ prefix | 0 | - |
| var (JavaScript) | 0 | - |

**Largest files**

| File | Lines |
|------|-------|
| `src/ArcadeMania.Core/Games/Simulation.cs` | 331 |
| `src/ArcadeMania.Core/Games/Arcade1.cs` | 292 |
| `src/ArcadeMania.App/Pages/GamePage.cs` | 263 |
| `src/ArcadeMania.Core/Games/Fighting.cs` | 211 |
| `src/ArcadeMania.Core/Security/Security.cs` | 186 |

### async void methods

Found 4 time(s).

| File | Line | Method |
|------|------|--------|
| `src/ArcadeMania.App/Pages/BasePage.cs` | 63 | `GoBack` |
| `src/ArcadeMania.App/Pages/GamePage.cs` | 191 | `Replace` |

**Example from this repo**

```csharp
protected void RegisterFocusable(View v) => _focusables.Add(v);

// ---------- navigation ----------
protected async void GoBack()
{
    try { if (Navigation.NavigationStack.Count > 1) await Navigation.PopAsync(); else ConfirmExit(); } catch { }
}
```

**Rule:** Use `async Task`. Use `async void` only for event handlers.

**Why:** Exceptions in async void crash the app.

**How to fix:** Change the return type to `Task` and await the call.

**Test example**

```csharp
[Fact]
public void GoBack_DoesNotThrow()
{
    // Arrange: create BasePage with test data. Adapt the arguments.
    var sut = new BasePage(/* test dependencies */);

    // Act
    var result = sut.GoBack(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

### Blocking on tasks (.Result / .Wait())

Found 2 time(s).

| File | Line | Method |
|------|------|--------|
| `src/ArcadeMania.App/Services/AppServices.cs` | 16 | `GetOrCreateKey` |

**Example from this repo**

```csharp
if (_cached is not null) return _cached;
try
{
    var existing = SecureStorage.Default.GetAsync(Name).GetAwaiter().GetResult();
    if (!string.IsNullOrEmpty(existing)) return _cached = Convert.FromBase64String(existing);
    var key = AesGcmCrypto.NewKey();
    SecureStorage.Default.SetAsync(Name, Convert.ToBase64String(key)).GetAwaiter().GetResult();
    return _cached = key;
```

**Rule:** Await the task.

**Why:** Blocking can deadlock the UI thread.

**How to fix:** Make the caller async and use `await`.

**Test example**

```csharp
[Fact]
public void GetOrCreateKey_DoesNotThrow()
{
    // Arrange: create SecureStorageKeyProvider with test data. Adapt the arguments.
    var sut = new SecureStorageKeyProvider(/* test dependencies */);

    // Act
    var result = sut.GetOrCreateKey(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

### Empty catch blocks

Found 12 time(s).

| File | Line | Method |
|------|------|--------|
| `src/ArcadeMania.App/App.cs` | 18 | `App` |
| `src/ArcadeMania.App/MauiProgram.cs` | 27 | `CreateMauiApp` |
| `src/ArcadeMania.App/Pages/BasePage.cs` | 54 | `Btn` |

**Example from this repo**

```csharp
#if ANDROID
        Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (_, e) => e.Handled = true;
#endif
        try { Theme.Load(); } catch { }
    }

    protected override Window CreateWindow(Microsoft.Maui.IActivationState? activationState)
    {
```

**Rule:** Log or handle each exception.

**Why:** Empty catch hides errors.

**How to fix:** Log the exception. Show a clear message.

**Test example**

```csharp
[Fact]
public void App_DoesNotThrow()
{
    // Arrange: create App with test data. Adapt the arguments.
    var sut = new App(/* test dependencies */);

    // Act
    var result = sut.App(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

### Catch all exceptions

Found 1 time(s).

| File | Line | Method |
|------|------|--------|
| `src/ArcadeMania.App/Pages/GamePage.cs` | 134 | `dt` |

**Example from this repo**

```csharp
    if (_game.GameOver && !_overlay.IsVisible) ShowGameOver();
    _view.Invalidate();
}
catch (Exception)
{
    // A game must never take the app down: restart this game cleanly.
    _game = _entry.Create(); _drawable.Reset();
    _status.Text = "Recovered from an error — game restarted";
```

**Rule:** Catch only exceptions you can handle. Keep one global handler.

**Why:** Broad catches can hide real bugs.

**How to fix:** Catch a specific type, or rethrow after logging.

**Test example**

```csharp
[Fact]
public void dt_DoesNotThrow()
{
    // Arrange: create GamePage with test data. Adapt the arguments.
    var sut = new GamePage(/* test dependencies */);

    // Act
    var result = sut.dt(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

### Console.WriteLine in app code

Found 1 time(s).

| File | Line | Method |
|------|------|--------|
| `tools/ArcadeMania.Shots/Program.cs` | 34 | `Run` |

**Example from this repo**

```csharp
    game.Draw(c);
    var path = Path.Combine(outDir, $"{b.Key}.png");
    using (var fs = File.Create(path)) ctx.WriteToStream(fs);
    Console.WriteLine($"{path}  #{entry.Number} {entry.Title}  score={game.Score}");
}

static void Drive(string key, InputState i, Random r, int f, float t)
{
```

**Rule:** Use `ILogger`.

**Why:** Console output is lost in apps and services.

**How to fix:** Inject `ILogger<T>` and log with levels.

**Test example**

```csharp
[Fact]
public void Run_DoesNotThrow()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = Program.Run(/* input */);

    // Assert: the method completes without an unhandled exception.
    Assert.NotNull(result);
}
```

**Impact:** Fewer crashes and clearer code.

| Pros of the fix | Cons of the fix |
|------|------|
| Safer, consistent code | Small refactor effort |

---

## Reference (general rules)

The rules below apply to all repositories.


These rules apply to all code in this repository.
C# rules come first. JavaScript and TypeScript rules follow.

### General rules

1. Keep the code simple. Do not write 1000 lines when 100 lines do the task.
2. Write one responsibility in one class.
3. Keep a method short. Try to keep it below 30 lines.
4. Give each name a clear meaning. Do not use abbreviations.
5. Do not repeat code. Move shared code into one method.
6. Use the standard library before you write new code.
7. Use in-house or free code before paid or restricted packages.

### C# naming

| Item | Style | Example |
|------|-------|---------|
| Class, record, struct | PascalCase | `InvoiceService` |
| Interface | `I` + PascalCase | `IInvoiceRepository` |
| Method | PascalCase verb | `CalculateTotal()` |
| Async method | ends with `Async` | `SaveAsync()` |
| Property | PascalCase | `CreatedOn` |
| Local variable, parameter | camelCase | `invoiceId` |
| Private field | `_` + camelCase | `_logger` |
| Constant | PascalCase | `MaxRetryCount` |

### C# rules

1. Turn on nullable reference types (`<Nullable>enable</Nullable>`).
2. Use `async` and `await` for all I/O. Do not use `.Result` or `.Wait()`.
3. Pass a `CancellationToken` to each async method that can take a long time.
4. Use dependency injection. Do not use `new` for services.
5. Use `record` for data that does not change.
6. Use `using` or `await using` for each `IDisposable` object.
7. Catch only the exceptions that you can handle.
8. Log each exception with structured logging. Do not log secrets.
9. Validate all input at the boundary (API, UI, file).
10. Write XML doc comments on public types and methods.

### Error handling

1. Do not let the app crash. Add a global exception handler.
2. Show a clear message to the user when an error occurs.
3. Return `ProblemDetails` from APIs for errors.
4. Use the Result pattern for expected failures. Use exceptions for unexpected failures.

### JavaScript and TypeScript

1. Use TypeScript with `strict` mode when possible.
2. Use `const` by default. Use `let` only when the value changes.
3. Do not use `var`.
4. Use `async` and `await`. Do not chain long `.then()` calls.
5. Use camelCase for variables and functions. Use PascalCase for components and classes.

### UI rules

1. Make each screen fit phones, tablets, desktops, and screens up to 8K.
2. Give each screen a Back button and a Home button.
3. Make the phone Back button go to the previous screen. It must not close the app.
4. Do not close a screen automatically.
5. Show the hand cursor on each clickable item.
6. Show a loader while a process runs. Remove the loader when the process stops.

### Tests

1. Write unit tests for business logic.
2. Write tests that start the app and check that it does not crash.
3. Name a test `Method_Condition_Result`. Example: `Save_EmptyName_ReturnsError`.
4. Use the Arrange, Act, Assert layout.

