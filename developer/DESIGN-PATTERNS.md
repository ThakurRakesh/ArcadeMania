# Design Patterns: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| Factory | 3 | `src/ArcadeMania.App/MauiProgram.cs` |
| Singleton (DI) | 1 | `src/ArcadeMania.Core/Catalog/GameCatalog.cs` |
| Observer (events / INotifyPropertyChanged) | 1 | `src/ArcadeMania.App/Services/ControllerHub.cs` |
| Builder | 6 | `src/ArcadeMania.App/MauiProgram.cs` |
| Strategy (one interface, many implementations) | 1 | `src/ArcadeMania.Core/Security/Security.cs` |

## Found in this repository

### Factory

Found **3** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/MauiProgram.cs` | 8 | `MauiProgram` | `CreateMauiApp` |
| `src/ArcadeMania.App/Services/AppServices.cs` | 35 | `AppServices` | `Create` |
| `src/ArcadeMania.Core/Engine/Engine.cs` | 83 | `VariantSpec` | `Create` |

**Example from this repo**

```csharp
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
```

**When:** Use it when the caller must not know which concrete class to create.

**Why:** Creation logic stays in one place.

**How:**

1. Put the creation logic in a factory method or class.
2. Return the interface.

**Use case in this repo:** `MauiProgram.CreateMauiApp` in `src/ArcadeMania.App/MauiProgram.cs` uses this. Objects are created through this factory.

**Test example**

```csharp
[Fact]
public void CreateMauiApp_Create_ReturnsCorrectType()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = MauiProgram.CreateMauiApp(/* input */);

    // Assert: the factory returns the expected type.
    Assert.NotNull(result);
}
```

**Impact:** Fewer `new` calls spread across code.

| Pros | Cons |
|------|------|
| Central creation | Indirection |

### Singleton (DI)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Catalog/GameCatalog.cs` | 37 | `GameCatalog` | `Run` |

**Example from this repo**

```csharp
    new("blade", "Blade Duel", GameCategory.Fighting, "⚔️", "Weapon duels: sword, spear, katana, knight.", () => new BladeDuelGame()),
];

private static readonly Lazy<IReadOnlyList<CatalogEntry>> _all = new(Build);
public static IReadOnlyList<CatalogEntry> All => _all.Value;

private static IReadOnlyList<CatalogEntry> Build()
{
```

**When:** Use it when the app needs exactly one instance.

**Why:** Shares one expensive object.

**How:**

1. Register with `AddSingleton`.
2. Make the class thread-safe.
3. Do not use a static `Instance` property.

**Use case in this repo:** `GameCatalog.Run` in `src/ArcadeMania.Core/Catalog/GameCatalog.cs` uses this. One shared instance serves the app.

**Test example**

```csharp
[Fact]
public void Run_TwoResolves_SameInstance()
{
    // Arrange: create GameCatalog with test data. Adapt the arguments.
    var sut = new GameCatalog(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: two resolves return the same instance.
    Assert.Same(result, result);
}
```

**Impact:** Less memory and setup time.

| Pros | Cons |
|------|------|
| One instance | Shared state risk |
|  | Hard to test if static |

### Observer (events / INotifyPropertyChanged)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Services/ControllerHub.cs` | 13 | `ControllerHub` | `Run` |

**Example from this repo**

```csharp
public static class ControllerHub
{
    public static InputState GameInput { get; } = new();
    public static event Action<NavCommand>? Nav;
    public static bool GameActive { get; set; }
    public static bool ControllerConnected { get; set; }

    static readonly GamepadMapper Mapper = new();
```

**When:** Use it when many parts must react to a change.

**Why:** The sender does not know the receivers.

**How:**

1. Raise an event or `PropertyChanged`.
2. Subscribe where you need the change.
3. Unsubscribe when the receiver closes.

**Use case in this repo:** `ControllerHub.Run` in `src/ArcadeMania.App/Services/ControllerHub.cs` uses this. The UI updates when the data changes.

**Test example**

```csharp
[Fact]
public void Run_PropertyChange_RaisesEvent()
{
    // Arrange: create ControllerHub with test data. Adapt the arguments.
    var sut = new ControllerHub(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the PropertyChanged event is raised.
    Assert.NotNull(result);
}
```

**Impact:** Loose coupling. Leak risk if you do not unsubscribe.

| Pros | Cons |
|------|------|
| Decoupled updates | Memory leaks |
|  | Hard to trace |

### Builder

Found **6** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/MauiProgram.cs` | 8 | `MauiProgram` | `CreateMauiApp` |
| `src/ArcadeMania.App/Platforms/Android/MainApplication.cs` | 14 | `MainApplication` | `MainApplication` |
| `src/ArcadeMania.App/Platforms/MacCatalyst/AppDelegate.cs` | 8 | `AppDelegate` | `Run` |

**Example from this repo**

```csharp
public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
```

**When:** Use it when an object has many optional parts.

**Why:** Construction stays readable.

**How:**

1. Call setup methods one by one.
2. Call `Build()` at the end.

**Use case in this repo:** `MauiProgram.CreateMauiApp` in `src/ArcadeMania.App/MauiProgram.cs` uses this. The app is set up step by step.

**Test example**

```csharp
[Fact]
public void CreateMauiApp_Build_ReturnsObject()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = MauiProgram.CreateMauiApp(/* input */);

    // Assert: Build returns a configured object.
    Assert.NotNull(result);
}
```

**Impact:** Clear setup code.

| Pros | Cons |
|------|------|
| Readable setup | Extra class |

### Strategy (one interface, many implementations)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 64 | `IKeyProvider` | `InMemoryKeyProvider` |

**Example from this repo**

```csharp
}

/// <summary>Supplies the per-install AES key (MAUI: OS keystore via SecureStorage; tests: in-memory).</summary>
public interface IKeyProvider { byte[] GetOrCreateKey(); }

public sealed class InMemoryKeyProvider : IKeyProvider
{
    private readonly byte[] _key = AesGcmCrypto.NewKey();
```

**When:** Use it when the algorithm changes at runtime.

**Why:** Add a new behavior with a new class.

**How:**

1. Define the interface.
2. Make one class for each behavior.
3. Select the class at runtime or with DI.

**Use case in this repo:** `IKeyProvider.InMemoryKeyProvider` in `src/ArcadeMania.Core/Security/Security.cs` uses this. The app swaps behaviors through this interface.

**Test example**

```csharp
[Fact]
public void InMemoryKeyProvider_EachStrategy_GivesOwnResult()
{
    // Arrange: create IKeyProvider with test data. Adapt the arguments.
    var sut = new IKeyProvider(/* test dependencies */);

    // Act
    var result = sut.InMemoryKeyProvider(/* input */);

    // Assert: each implementation gives its own result.
    Assert.NotNull(result);
}
```

**Impact:** Open/closed design.

| Pros | Cons |
|------|------|
| Extensible | More classes |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| Repository | Use it to hide data access behind an interface. |
| Command (ICommand / RelayCommand) | Use it to bind a button to an action in MVVM. |
| MVVM (ViewModels) | Use it for each MAUI, WPF, or Blazor screen with logic. |
| Middleware (Chain of Responsibility) | Use it for steps that each request must pass (auth, logging, rate limit). |
| Options pattern | Use it for typed settings. |
| Adapter / Wrapper | Use it to wrap a third-party API in your own interface. |
| State machine (enum + switch) | Use it when behavior depends on the current state. |

---

## Reference (general rules)

The rules below apply to all repositories.


A design pattern is a tested solution to a common design problem.
Use a pattern only when it solves a real problem in the code.

### Creational patterns

| Pattern | Use it when | .NET example |
|---------|-------------|--------------|
| Factory Method | The caller must not know the concrete class. | `IHttpClientFactory` |
| Builder | An object has many optional parts. | `WebApplication.CreateBuilder()` |
| Singleton | The app needs exactly one instance. | `services.AddSingleton<T>()` |
| Options | A class needs typed settings. | `IOptions<T>` |

NOTE: Use the DI container for singletons. Do not write a static `Instance` property.

### Structural patterns

| Pattern | Use it when | Example |
|---------|-------------|---------|
| Adapter | You must use a class with a different interface. | Wrap a third-party SDK in your interface. |
| Decorator | You add behavior without a change to the class. | Caching or logging around a repository. |
| Facade | You give one simple entry to a complex subsystem. | `PaymentFacade` |
| Proxy | You control access to an object. | Lazy load, access check. |

```csharp
public sealed class CachedProductRepository(IProductRepository inner, IMemoryCache cache) : IProductRepository
{
    public Task<Product?> GetAsync(int id, CancellationToken ct) =>
        cache.GetOrCreateAsync($"product:{id}", _ => inner.GetAsync(id, ct));
}
```

### Behavioral patterns

| Pattern | Use it when | Example |
|---------|-------------|---------|
| Strategy | You select an algorithm at runtime. | Discount rules, payment methods. |
| Observer | Many objects must know about a change. | C# events, `IObservable<T>`. |
| Command | You queue, log, or undo actions. | Undo stack in an editor. |
| Mediator | Many components talk to each other. | In-house request dispatcher. |
| State | Behavior changes with the state. | Order status, game state. |
| Chain of Responsibility | Many handlers can process a request. | ASP.NET Core middleware. |
| Template Method | Steps are fixed but details change. | Base import class. |

### Patterns for distributed systems

| Pattern | Purpose |
|---------|---------|
| Repository | Hides data access behind an interface. |
| Result | Returns success or failure without exceptions. |
| Circuit Breaker | Stops calls to a failing service. |
| Retry with backoff | Retries a temporary failure. |
| Outbox | Sends messages safely after a database commit. |
| CQRS | Separates reads from writes. |
| Idempotency key | Makes a repeated request safe. |

### Anti-patterns to avoid

1. God class: one class does too much.
2. Service locator: classes get services from a static container.
3. Magic numbers: numbers with no name.
4. Deep inheritance: more than two levels.

