# SOLID Principles: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## S: Single Responsibility

A class must have one reason to change. Large classes often do too much.

**Largest classes in this repo (candidates to split)**

| Class | File | Lines |
|-------|------|-------|
| `LifeLabGame` | `src/ArcadeMania.Core/Games/Simulation.cs` | 331 |
| `SnakeGame` | `src/ArcadeMania.Core/Games/Arcade1.cs` | 292 |
| `GamePage` | `src/ArcadeMania.App/Pages/GamePage.cs` | 263 |
| `FightGameBase` | `src/ArcadeMania.Core/Games/Fighting.cs` | 211 |
| `AesGcmCrypto` | `src/ArcadeMania.Core/Security/Security.cs` | 186 |

**Example from this repo:** `LifeLabGame` has 331 lines.

```csharp
namespace ArcadeMania.Core.Games;

// ======================= LIFE LAB (cellular automata) =======================
public sealed class LifeLabGame : GameBase
{
    const int Cols = 80, Rows = 45; const float Cell = 20f;
    static readonly (string name, int[] birth, int[] survive)[] Rules =
    [
```

**When:** Split a class when it has more than one job (UI, data, rules) or more than about 400 lines.
**Why:** Small classes are easier to test and to change.
**How:**

1. List the jobs of the class.
2. Move each job to a new class with an interface.
3. Inject the new classes.
4. Run the tests after each move.

**Test example**

```csharp
[Fact]
public void Run_SingleJob_WorksAlone()
{
    // Arrange: create LifeLabGame with test data. Adapt the arguments.
    var sut = new LifeLabGame(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the new class does its one job without the others.
    Assert.NotNull(result);
}
```

**Impact:** Smaller, focused classes. More files.

| Pros | Cons |
|------|------|
| Easy to test | More files |
| Fewer merge conflicts | More DI setup |

## O: Open/Closed

Add new behavior with a new class. Do not edit tested code.

**Interfaces with more than one implementation in this repo**

| Interface | Implementations |
|-----------|-----------------|
| `IKeyProvider` | `InMemoryKeyProvider`, `SecureStorageKeyProvider` |

**Example from this repo**

```csharp
}

/// <summary>Supplies the per-install AES key (MAUI: OS keystore via SecureStorage; tests: in-memory).</summary>
public interface IKeyProvider { byte[] GetOrCreateKey(); }

public sealed class InMemoryKeyProvider : IKeyProvider
{
    private readonly byte[] _key = AesGcmCrypto.NewKey();
```

**How:** To add a new behavior, add a new class that implements `IKeyProvider`. Register it. Do not change the existing classes.

**Test example**

```csharp
[Fact]
public void InMemoryKeyProvider_NewImplementation_Works()
{
    // Arrange: create IKeyProvider with test data. Adapt the arguments.
    var sut = new IKeyProvider(/* test dependencies */);

    // Act
    var result = sut.InMemoryKeyProvider(/* input */);

    // Assert: the new implementation works without changes to the old ones.
    Assert.NotNull(result);
}
```

**Impact:** New features do not break old ones.

| Pros | Cons |
|------|------|
| Safe extension | More classes |

## L: Liskov Substitution

A derived class must work in each place where its base class works.

No `NotImplementedException` or `NotSupportedException` found. Good.

## I: Interface Segregation

Clients must not depend on methods that they do not use.

**Interfaces in this repo by member count**

| Interface | Members | File |
|-----------|---------|------|
| `IKeyProvider` | 1 | `src/ArcadeMania.Core/Security/Security.cs` |

**Advice:** The interfaces are small. Keep them small.

## D: Dependency Inversion

High-level code depends on interfaces. DI supplies the concrete class.

DI registrations found: **0**. Direct `new ...Service/Repository(...)` calls found: **0**.

| Pros | Cons |
|------|------|
| Testable code | Needs a DI container |
| Easy to swap parts | More interfaces |

---

## Reference (general rules)

The rules below apply to all repositories.


SOLID is a set of five design principles.
Use them to make code easy to change, test, and extend.

### S: Single Responsibility Principle

A class has one reason to change.

Bad: `UserService` validates input, saves to the database, and sends email.

Good: Use `UserValidator`, `UserRepository`, and `EmailSender`.

### O: Open/Closed Principle

A class is open for extension and closed for change.
Add new behavior with a new class. Do not edit tested code.

```csharp
public interface IDiscountRule { decimal Apply(decimal total); }
public sealed class FestivalDiscount : IDiscountRule { public decimal Apply(decimal t) => t * 0.9m; }
```

### L: Liskov Substitution Principle

A derived class must work in all places where its base class works.
A derived class must not throw for a call that the base class accepts.

Bad: `ReadOnlyList : List` that throws on `Add()`.

### I: Interface Segregation Principle

A client must not depend on methods that it does not use.
Make small interfaces.

Bad: `IRepository` with 20 methods.

Good: `IReader<T>` and `IWriter<T>`.

### D: Dependency Inversion Principle

High-level code depends on abstractions, not on concrete classes.
Use dependency injection to supply the concrete class.

```csharp
builder.Services.AddScoped<IInvoiceRepository, SqlInvoiceRepository>();

public sealed class InvoiceService(IInvoiceRepository repo) { }
```

### Review checklist

1. Each class has one reason to change.
2. New behavior uses a new class, not an edit to a tested class.
3. Derived classes do not break the base contract.
4. Interfaces are small.
5. Constructors receive interfaces, not concrete classes.

