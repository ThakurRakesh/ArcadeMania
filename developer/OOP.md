# Object-Oriented Programming: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| Encapsulation (private fields) | 11 | `src/ArcadeMania.Core/Engine/Engine.cs` |
| Abstraction (interfaces) | 1 | `src/ArcadeMania.Core/Security/Security.cs` |
| Inheritance (base classes) | 24 | `src/ArcadeMania.App/App.cs` |
| Polymorphism (override) | 61 | `src/ArcadeMania.App/App.cs` |
| Abstract classes | 3 | `src/ArcadeMania.App/Pages/BasePage.cs` |
| Sealed classes | 29 | `src/ArcadeMania.App/App.cs` |
| Records (immutable data) | 5 | `src/ArcadeMania.Core/Catalog/GameCatalog.cs` |

## Found in this repository

### Encapsulation (private fields)

Found **11** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Engine/Engine.cs` | 12 | `InputState` | `Run` |
| `src/ArcadeMania.Core/Engine/Gamepad.cs` | 16 | `GamepadMapper` | `Run` |
| `src/ArcadeMania.Core/Security/Security.cs` | 68 | `InMemoryKeyProvider` | `Run` |

**Example from this repo**

```csharp
/// <summary>Unified input from touch buttons, keyboard, pointer and gamepads (Xbox / PlayStation / generic).</summary>
public sealed class InputState
{
    private readonly bool[] _held = new bool[7];
    private readonly bool[] _tap = new bool[7];
    private readonly object _gate = new();

    public float PointerX, PointerY;      // world coordinates
```

**When:** Use it for each field that holds state.

**Why:** Only the class can change its data. Rules stay in one place.

**How:**

1. Make the field private.
2. Give access through a method or a property.
3. Validate the value in that method.

**Use case in this repo:** `InputState.Run` in `src/ArcadeMania.Core/Engine/Engine.cs` uses this. The class hides its state behind members.

**Test example**

```csharp
[Fact]
public void Run_InvalidValue_IsRejected()
{
    // Arrange: create InputState with test data. Adapt the arguments.
    var sut = new InputState(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: an invalid value does not change the state.
    Assert.Throws<ArgumentException>(() => sut.Run());
}
```

**Impact:** Fewer bugs from outside changes.

| Pros | Cons |
|------|------|
| Safe state | More code than public fields |
| Easy to change inside |  |

### Abstraction (interfaces)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 64 | `IKeyProvider` | `Run` |

**Example from this repo**

```csharp
}

/// <summary>Supplies the per-install AES key (MAUI: OS keystore via SecureStorage; tests: in-memory).</summary>
public interface IKeyProvider { byte[] GetOrCreateKey(); }

public sealed class InMemoryKeyProvider : IKeyProvider
{
    private readonly byte[] _key = AesGcmCrypto.NewKey();
```

**When:** Use an interface for each service that has more than one implementation, or that you must fake in tests.

**Why:** Callers depend on what a service does, not how.

**How:**

1. Define the interface with the minimum members.
2. Implement it in a class.
3. Register it in dependency injection.

**Use case in this repo:** `IKeyProvider.Run` in `src/ArcadeMania.Core/Security/Security.cs` uses this. Other classes use this interface, not the concrete class.

**Test example**

```csharp
[Fact]
public void Run_FakeDependency_IsUsed()
{
    // Arrange: create IKeyProvider with test data. Adapt the arguments.
    var sut = new IKeyProvider(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the fake implementation is called.
    Assert.NotNull(result);
}
```

**Impact:** Easy tests and swaps.

| Pros | Cons |
|------|------|
| Testable | One more file |
| Loose coupling | Can be over-used |

### Inheritance (base classes)

Found **24** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 8 | `App` | `Run` |
| `src/ArcadeMania.App/Pages/BasePage.cs` | 7 | `BasePage` | `Run` |
| `src/ArcadeMania.App/Pages/CategoriesPage.cs` | 7 | `CategoriesPage` | `Run` |

**Example from this repo**

```csharp
namespace ArcadeMania.App;

public sealed class App : Application
{
    public App()
    {
        // The app must never crash: log and swallow anything that escapes.
```

**When:** Use it only for a true 'is a' relation.

**Why:** Shared code lives in the base class.

**How:**

1. Keep the hierarchy to two levels or less.
2. Mark the class `sealed` if no class inherits from it.
3. Prefer composition when you are not sure.

**Use case in this repo:** `App.Run` in `src/ArcadeMania.App/App.cs` uses this. The class reuses its base class behavior.

**Test example**

```csharp
[Fact]
public void Run_BaseBehavior_Works()
{
    // Arrange: create App with test data. Adapt the arguments.
    var sut = new App(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the inherited behavior gives the expected result.
    Assert.NotNull(result);
}
```

**Impact:** Less repeated code. Tighter coupling.

| Pros | Cons |
|------|------|
| Code reuse | Fragile base class |
|  | Hard to change |

### Polymorphism (override)

Found **61** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 21 | `App` | `CreateWindow` |
| `src/ArcadeMania.App/Pages/BasePage.cs` | 75 | `BasePage` | `ConfirmExit` |
| `src/ArcadeMania.App/Pages/GameListPage.cs` | 114 | `GameListPage` | `GameListPage` |

**Example from this repo**

```csharp
    try { Theme.Load(); } catch { }
}

protected override Window CreateWindow(Microsoft.Maui.IActivationState? activationState)
{
    var root = new NavigationPage(new PlayPage());
    root.SetDynamicResource(NavigationPage.BarBackgroundColorProperty, "Surface");
    var window = new Window(root) { Title = "ArcadeMania", MinimumWidth = 360, MinimumHeight = 560 };
```

**When:** Use it when each type must do a step its own way.

**Why:** One call works for all derived types.

**How:**

1. Declare `virtual` or `abstract` in the base.
2. Use `override` in the derived class.
3. Call the base only if you need its logic.

**Use case in this repo:** `App.CreateWindow` in `src/ArcadeMania.App/App.cs` uses this. The class changes base behavior.

**Test example**

```csharp
[Fact]
public void CreateWindow_Override_ReturnsDerivedResult()
{
    // Arrange: create App with test data. Adapt the arguments.
    var sut = new App(/* test dependencies */);

    // Act
    var result = sut.CreateWindow(/* input */);

    // Assert: the derived class result is returned.
    Assert.NotNull(result);
}
```

**Impact:** Removes `if/switch` on type.

| Pros | Cons |
|------|------|
| Extensible | Harder to follow the flow |

### Abstract classes

Found **3** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Pages/BasePage.cs` | 7 | `BasePage` | `Run` |
| `src/ArcadeMania.Core/Engine/Engine.cs` | 97 | `GameBase` | `Run` |
| `src/ArcadeMania.Core/Games/Fighting.cs` | 9 | `FightGameBase` | `Run` |

**Example from this repo**

```csharp
/// <summary>Every screen gets Back, Home and Exit; hardware/controller Back always goes to the previous screen (never exits);
/// D-pad / stick moves a highlight between buttons and A (✕) activates it.</summary>
public abstract class BasePage : ContentPage
{
    readonly List<View> _focusables = new();
    int _focus = -1;
    protected bool IsRoot { get; init; }
```

**When:** Use it when derived classes share code and must fill in some steps.

**Why:** It forces derived classes to implement key steps.

**How:**

1. Put shared code in the abstract class.
2. Mark required steps `abstract`.

**Use case in this repo:** `BasePage.Run` in `src/ArcadeMania.App/Pages/BasePage.cs` uses this. Derived classes complete this template.

**Test example**

```csharp
[Fact]
public void Run_DerivedClass_ImplementsSteps()
{
    // Arrange: create BasePage with test data. Adapt the arguments.
    var sut = new BasePage(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: each abstract step is implemented.
    Assert.NotNull(result);
}
```

**Impact:** Consistent behavior.

| Pros | Cons |
|------|------|
| Shared code + contract | Single inheritance only |

### Sealed classes

Found **29** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 8 | `App` | `Run` |
| `src/ArcadeMania.App/Pages/CategoriesPage.cs` | 7 | `CategoriesPage` | `Run` |
| `src/ArcadeMania.App/Pages/GameListPage.cs` | 8 | `GameListPage` | `Run` |

**Example from this repo**

```csharp
namespace ArcadeMania.App;

public sealed class App : Application
{
    public App()
    {
        // The app must never crash: log and swallow anything that escapes.
```

**When:** Use it for each class that is not designed for inheritance.

**Why:** It stops misuse and lets the JIT optimize calls.

**How:**

1. Add `sealed` to the class.

**Use case in this repo:** `App.Run` in `src/ArcadeMania.App/App.cs` uses this. The class cannot be inherited.

**Test example**

```csharp
[Fact]
public void Run_Behavior_Works()
{
    // Arrange: create App with test data. Adapt the arguments.
    var sut = new App(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the behavior is correct.
    Assert.NotNull(result);
}
```

**Impact:** Slightly faster calls. Safer design.

| Pros | Cons |
|------|------|
| Clear intent | Cannot extend later without a change |
| Faster |  |

### Records (immutable data)

Found **5** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Catalog/GameCatalog.cs` | 6 | `BaseGame` | `Run` |
| `src/ArcadeMania.Core/Engine/Engine.cs` | 55 | `Palette` | `Palette` |
| `src/ArcadeMania.Core/Engine/Gamepad.cs` | 5 | `struct` | `PadSnapshot` |

**Example from this repo**

```csharp
namespace ArcadeMania.Core.Catalog;

public sealed record BaseGame(string Key, string Title, GameCategory Category, string Icon, string Description, Func<GameBase> Factory);

public sealed record CatalogEntry(int Number, BaseGame Base, VariantSpec Variant)
{
    public string Title => $"{Base.Title}: {Variant.Flavor}";
```

**When:** Use a record for data that does not change.

**Why:** Value equality and immutability come free.

**How:**

1. Declare `record Name(...)`.
2. Use `with` to make a changed copy.

**Use case in this repo:** `BaseGame.Run` in `src/ArcadeMania.Core/Catalog/GameCatalog.cs` uses this. The type carries data between layers.

**Test example**

```csharp
[Fact]
public void Run_SameValues_AreEqual()
{
    // Arrange: create BaseGame with test data. Adapt the arguments.
    var sut = new BaseGame(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: two records with the same values are equal.
    Assert.Equal(result, result);
}
```

**Impact:** Fewer side effects.

| Pros | Cons |
|------|------|
| Value equality | Not for entities with identity |
| Short syntax |  |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| Composition (constructor dependencies) | Use it to build a class from smaller services. |
| Classes (JavaScript/TypeScript) | Use classes for objects with state and behavior. |

---

## Reference (general rules)

The rules below apply to all repositories.


This file gives the four OOP principles and how to use them in this code.

### 1. Encapsulation

Encapsulation keeps data and the methods that change it in one class.
Other code changes the data only through these methods.

1. Make fields `private`.
2. Give public access only through methods or properties.
3. Validate the value in the method that changes it.

```csharp
public sealed class Wallet
{
    private decimal _balance;

    public decimal Balance => _balance;

    public void Deposit(decimal amount)
    {
        if (amount <= 0) throw new ArgumentOutOfRangeException(nameof(amount));
        _balance += amount;
    }
}
```

### 2. Abstraction

Abstraction shows what an object does. It hides how the object does it.

1. Define an interface for each external service.
2. Let the caller use the interface, not the concrete class.

```csharp
public interface IFileStore
{
    Task SaveAsync(string path, Stream data, CancellationToken ct);
}
```

### 3. Inheritance

Inheritance lets a class use the members of a base class.

1. Use inheritance only for a true "is a" relation.
2. Keep the hierarchy short. Use a maximum of two levels.
3. Use composition when you are not sure.
4. Mark a class `sealed` if no class must inherit from it.

### 4. Polymorphism

Polymorphism lets one call do different things for different types.

```csharp
public abstract class Shape { public abstract double Area(); }
public sealed class Circle(double r) : Shape { public override double Area() => Math.PI * r * r; }
public sealed class Square(double s) : Shape { public override double Area() => s * s; }
```

### Composition over inheritance

Composition puts one object inside another object.
It is easier to change and to test than inheritance.

```csharp
public sealed class ReportService(IFileStore store, IPdfWriter writer) { }
```

### Checklist

1. Each class has one clear responsibility.
2. Fields are private.
3. Callers use interfaces.
4. The inheritance hierarchy has a maximum of two levels.

