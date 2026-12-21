# Data Structures and Algorithms: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| List<T> (dynamic array) | 11 | `src/ArcadeMania.App/Pages/BasePage.cs` |
| Dictionary<TKey,TValue> (hash map) | 4 | `src/ArcadeMania.App/App.cs` |
| Queue<T> (first in, first out) | 1 | `src/ArcadeMania.Core/Security/Security.cs` |
| Concurrent collections / Channel<T> | 1 | `src/ArcadeMania.Core/Security/Security.cs` |
| Array (fixed size) | 11 | `src/ArcadeMania.App/Platforms/Windows/WinPlatform.cs` |
| Span<T> / Memory<T> / stackalloc | 3 | `src/ArcadeMania.App/Services/ControllerHub.cs` |
| LINQ queries | 19 | `src/ArcadeMania.App/App.cs` |
| Cache (memoization) | 5 | `src/ArcadeMania.App/Services/AppServices.cs` |
| Hashing (SHA-256 etc.) | 1 | `src/ArcadeMania.Core/Security/Security.cs` |
| Random / shuffle | 12 | `src/ArcadeMania.App/Pages/GamePage.cs` |

## Found in this repository

### List<T> (dynamic array)

Found **11** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Pages/BasePage.cs` | 9 | `BasePage` | `Run` |
| `src/ArcadeMania.App/Pages/GameListPage.cs` | 16 | `GameListPage` | `Run` |
| `src/ArcadeMania.Core/Catalog/GameCatalog.cs` | 21 | `GameCatalog` | `Run` |

**Example from this repo**

```csharp
/// D-pad / stick moves a highlight between buttons and A (✕) activates it.</summary>
public abstract class BasePage : ContentPage
{
    readonly List<View> _focusables = new();
    int _focus = -1;
    protected bool IsRoot { get; init; }

    protected BasePage()
```

**When:** Use it for an ordered list that you read by index or loop over.

**Why:** Add at the end is O(1). Read by index is O(1).

**How:**

1. Set the capacity if you know the count: `new List<T>(count)`.
2. Use `Add` to append.
3. Do not call `Contains` or `Remove` in a loop on large lists.

**Use case in this repo:** `BasePage.Run` in `src/ArcadeMania.App/Pages/BasePage.cs` uses this. The list keeps items in order for display or processing.

**Test example**

```csharp
[Fact]
public void Run_AddItems_KeepsOrder()
{
    // Arrange: create BasePage with test data. Adapt the arguments.
    var sut = new BasePage(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the items come back in the same order.
    Assert.NotNull(result);
}
```

**Impact:** Find is O(n). A `Contains` call inside a loop gives O(n²).

| Pros | Cons |
|------|------|
| Simple and fast for index access | Slow search by value |
| Low memory overhead | Insert or remove in the middle is O(n) |

### Dictionary<TKey,TValue> (hash map)

Found **4** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 39 | `App` | `VerifyIntegrityAsync` |
| `src/ArcadeMania.Core/Security/Security.cs` | 83 | `EncryptedSaveStore` | `Load` |
| `tests/ArcadeMania.Tests/StartupAndGameTests.cs` | 141 | `SecurityTests` | `Integrity_verifier_detects_modified_file` |

**Example from this repo**

```csharp
{
    if (!await FileSystem.AppPackageFileExistsAsync("integrity.json")) return;
    await using var s = await FileSystem.OpenAppPackageFileAsync("integrity.json");
    var manifest = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(s) ?? new();
    var (ok, failed) = IntegrityVerifier.Verify(AppContext.BaseDirectory, manifest);
    if (ok) return;
    var page = Current?.Windows.FirstOrDefault()?.Page;
    if (page is not null) await page.DisplayAlertAsync("ArcadeMania", $"This copy has been modified ({failed}) and cannot run.", "Close");
```

**When:** Use it when you find items by a key many times.

**Why:** Find, add, and remove by key are O(1) on average.

**How:**

1. Select a key type with a good hash (string, int, Guid).
2. Use `TryGetValue`. Do not call `ContainsKey` and then the indexer.
3. Set the capacity for large data.

**Use case in this repo:** `App.VerifyIntegrityAsync` in `src/ArcadeMania.App/App.cs` uses this. The class finds a value by its key without a loop.

**Test example**

```csharp
[Fact]
public void VerifyIntegrityAsync_KnownKey_ReturnsValue()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = App.VerifyIntegrityAsync(/* input */);

    // Assert: a known key returns its value and an unknown key returns null/false.
    Assert.NotNull(result);
}
```

**Impact:** Changes an O(n) search to O(1). Uses more memory than a list.

| Pros | Cons |
|------|------|
| O(1) lookup | No order |
| Clear key-based code | Not thread-safe |

### Queue<T> (first in, first out)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 154 | `BotGuard` | `Run` |

**Example from this repo**

```csharp
public sealed class BotGuard
{
    private readonly RateLimiter _limiter = new(capacity: 40, refillPerSecond: 30);
    private readonly Queue<long> _intervals = new(); private long _lastPress = -1;
    public bool Suspicious { get; private set; }

    public bool AllowPress(long nowMs)
    {
```

**When:** Use it to process items in arrival order, or for breadth-first search.

**Why:** Enqueue and Dequeue are O(1).

**How:**

1. Call `Enqueue` to add.
2. Call `TryDequeue` to remove.
3. Use `ConcurrentQueue<T>` or `Channel<T>` for many threads.

**Use case in this repo:** `BotGuard.Run` in `src/ArcadeMania.Core/Security/Security.cs` uses this. Work items wait in arrival order.

**Test example**

```csharp
[Fact]
public void Run_Dequeue_ReturnsFirstAdded()
{
    // Arrange: create BotGuard with test data. Adapt the arguments.
    var sut = new BotGuard(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the first item added is the first item out.
    Assert.NotNull(result);
}
```

**Impact:** Keeps order with O(1) cost.

| Pros | Cons |
|------|------|
| O(1) add and remove | No random access |
| Simple order | Not thread-safe |

### Concurrent collections / Channel<T>

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 112 | `ScoreCache` | `Run` |

**Example from this repo**

```csharp
/// <summary>In-memory cache of best scores with write-through to the encrypted store.</summary>
public sealed class ScoreCache
{
    private readonly ConcurrentDictionary<string, int> _best;
    private readonly EncryptedSaveStore? _store;
    public ScoreCache(EncryptedSaveStore? store) { _store = store; _best = new(store?.Load() ?? new()); }

    public int Best(int gameNumber) => _best.TryGetValue(Key(gameNumber), out var v) ? v : 0;
```

**When:** Use them when many threads read and write the same collection.

**Why:** They are thread-safe without your own locks.

**How:**

1. Use `ConcurrentDictionary.GetOrAdd` for caches.
2. Use `Channel<T>` for producer/consumer work.
3. Do not wrap them in `lock`.

**Use case in this repo:** `ScoreCache.Run` in `src/ArcadeMania.Core/Security/Security.cs` uses this. Background tasks share data safely.

**Test example**

```csharp
[Fact]
public void Run_ParallelAdds_AllStored()
{
    // Arrange: create ScoreCache with test data. Adapt the arguments.
    var sut = new ScoreCache(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: all items added from many tasks are stored.
    Assert.NotNull(result);
}
```

**Impact:** Stops race conditions. Small extra CPU cost.

| Pros | Cons |
|------|------|
| Thread-safe | Slower than normal collections on one thread |
| No manual locks |  |

### Array (fixed size)

Found **11** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Platforms/Windows/WinPlatform.cs` | 117 | `GamepadPoller` | `Poll` |
| `src/ArcadeMania.Core/Engine/Engine.cs` | 12 | `InputState` | `Run` |
| `src/ArcadeMania.Core/Games/Fighting.cs` | 204 | `StreetBrawlGame` | `Run` |

**Example from this repo**

```csharp
{
    // Sony layout over HID: 0 □, 1 ✕, 2 ○, 3 △, 4 L1, 5 R1, 8 Share/Create, 9 Options; axes 0/1 = left stick; switch 0 = D-pad
    var c = RawGameController.RawGameControllers[0];
    var buttons = new bool[c.ButtonCount]; var switches = new GameControllerSwitchPosition[c.SwitchCount]; var axes = new double[c.AxisCount];
    c.GetCurrentReading(buttons, switches, axes);
    bool Btn(int i) => i < buttons.Length && buttons[i];
    var sw = switches.Length > 0 ? switches[0] : GameControllerSwitchPosition.Center;
    bool Has(params GameControllerSwitchPosition[] p) => p.Contains(sw);
```

**When:** Use an array when the size does not change.

**Why:** Arrays are the fastest and smallest collection.

**How:**

1. Create it with the final size.
2. Use `Array.Sort` and `Array.BinarySearch` on it.
3. Use `Span<T>` to work on slices.

**Use case in this repo:** `GamepadPoller.Poll` in `src/ArcadeMania.App/Platforms/Windows/WinPlatform.cs` uses this. The class keeps a fixed set of values (grid, board, buffer).

**Test example**

```csharp
[Fact]
public void Poll_Index_ReturnsStoredValue()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = GamepadPoller.Poll(/* input */);

    // Assert: the value at an index is the value that was stored.
    Assert.NotNull(result);
}
```

**Impact:** O(1) index access. No resize cost.

| Pros | Cons |
|------|------|
| Fast | Fixed size |
| Low memory |  |

### Span<T> / Memory<T> / stackalloc

Found **3** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Services/ControllerHub.cs` | 38 | `ControllerHub` | `Pad` |
| `src/ArcadeMania.Core/Security/Security.cs` | 19 | `AesGcmCrypto` | `Encrypt` |

**Example from this repo**

```csharp
{
    lock (Gate)
    {
        Span<bool> before = stackalloc bool[7];
        for (int k = 0; k < 7; k++) before[k] = GameInput.Held((GameKey)k);
        Mapper.Apply(s, GameInput);
        _pad = s;
        for (int k = 0; k < 7; k++) if (!before[k] && GameInput.Held((GameKey)k)) RaiseFor((GameKey)k);
```

**When:** Use them in hot paths to read slices without copies.

**Why:** They stop extra allocations.

**How:**

1. Use `AsSpan()` on arrays and strings.
2. Use `stackalloc` only for small buffers (under 1 KB).
3. Do not store a Span in a field.

**Use case in this repo:** `ControllerHub.Pad` in `src/ArcadeMania.App/Services/ControllerHub.cs` uses this. The class parses or copies data without new arrays.

**Test example**

```csharp
[Fact]
public void Pad_ParseSlice_ReturnsValue()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = ControllerHub.Pad(/* input */);

    // Assert: the parsed value is correct.
    Assert.NotNull(result);
}
```

**Impact:** Less garbage collection.

| Pros | Cons |
|------|------|
| No copies | Cannot cross await |
| Fast | Harder to read |

### LINQ queries

Found **19** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 42 | `App` | `VerifyIntegrityAsync` |
| `src/ArcadeMania.App/Pages/BasePage.cs` | 83 | `BasePage` | `HandleNav` |
| `src/ArcadeMania.App/Pages/CategoriesPage.cs` | 27 | `CategoriesPage` | `Run` |

**Example from this repo**

```csharp
    var manifest = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(s) ?? new();
    var (ok, failed) = IntegrityVerifier.Verify(AppContext.BaseDirectory, manifest);
    if (ok) return;
    var page = Current?.Windows.FirstOrDefault()?.Page;
    if (page is not null) await page.DisplayAlertAsync("ArcadeMania", $"This copy has been modified ({failed}) and cannot run.", "Close");
    AppServices.ExitApp();
}
catch { /* missing/unreadable manifest in dev builds → continue */ }
```

**When:** Use LINQ for clear filter, map, and group code.

**Why:** It is short and easy to read.

**How:**

1. Use `Any()` instead of `Count() > 0`.
2. Call `ToList()` once if you read the result many times.
3. Avoid LINQ in very hot loops.

**Use case in this repo:** `App.VerifyIntegrityAsync` in `src/ArcadeMania.App/App.cs` uses this. The class filters and maps data.

**Test example**

```csharp
[Fact]
public void VerifyIntegrityAsync_Filter_ReturnsMatchingItems()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = App.VerifyIntegrityAsync(/* input */);

    // Assert: only matching items are returned.
    Assert.NotNull(result);
}
```

**Impact:** Each pass is O(n). Repeated enumeration costs more.

| Pros | Cons |
|------|------|
| Readable | Hidden allocations |
| Composable | Deferred execution can repeat work |

### Cache (memoization)

Found **5** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Services/AppServices.cs` | 11 | `SecureStorageKeyProvider` | `GetOrCreateKey` |
| `src/ArcadeMania.Core/Security/Security.cs` | 64 | `IKeyProvider` | `Run` |

**Example from this repo**

```csharp
const string Name = "arcademania.save.key.v1";
byte[]? _cached;

public byte[] GetOrCreateKey()
{
    if (_cached is not null) return _cached;
    try
    {
```

**When:** Use a cache when the same result is asked for many times.

**Why:** It removes repeated work or I/O.

**How:**

1. Select a key.
2. Set an expiry and a size limit.
3. Remove the entry when the data changes.

**Use case in this repo:** `SecureStorageKeyProvider.GetOrCreateKey` in `src/ArcadeMania.App/Services/AppServices.cs` uses this. The class keeps recent results.

**Test example**

```csharp
[Fact]
public void GetOrCreateKey_SecondCall_UsesCache()
{
    // Arrange: create SecureStorageKeyProvider with test data. Adapt the arguments.
    var sut = new SecureStorageKeyProvider(/* test dependencies */);

    // Act
    var result = sut.GetOrCreateKey(/* input */);

    // Assert: the second call does not call the data source again.
    Assert.NotNull(result);
}
```

**Impact:** Read time falls to O(1) after the first call.

| Pros | Cons |
|------|------|
| Fast repeat reads | Stale data risk |
|  | Uses memory |

### Hashing (SHA-256 etc.)

Found **1** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 173 | `IntegrityVerifier` | `Run` |

**Example from this repo**

```csharp
/// <summary>Anti-tamper: compares SHA-256 of shipped binaries with a signed-at-build manifest. On mismatch the app refuses to run and exits cleanly.</summary>
public static class IntegrityVerifier
{
    public static string Sha256File(string path) { using var s = File.OpenRead(path); return Convert.ToHexString(SHA256.HashData(s)); }

    /// <param name="manifest">file name → expected SHA-256 hex.</param>
    public static (bool ok, string? failedFile) Verify(string baseDir, IReadOnlyDictionary<string, string> manifest)
    {
```

**When:** Use a hash to check integrity or to make a fixed-size key.

**Why:** A hash detects changes.

**How:**

1. Use SHA-256 or better.
2. Compare hashes with `CryptographicOperations.FixedTimeEquals`.

**Use case in this repo:** `IntegrityVerifier.Run` in `src/ArcadeMania.Core/Security/Security.cs` uses this. The class checks data or files for changes.

**Test example**

```csharp
[Fact]
public void Run_SameInput_SameHash()
{
    // Arrange: create IntegrityVerifier with test data. Adapt the arguments.
    var sut = new IntegrityVerifier(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the same input gives the same hash.
    Assert.NotNull(result);
}
```

**Impact:** O(n) in the data size.

| Pros | Cons |
|------|------|
| Detects tampering | Not encryption |

### Random / shuffle

Found **12** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Pages/GamePage.cs` | 74 | `GamePage` | `GamePage` |
| `src/ArcadeMania.App/Pages/PlayPage.cs` | 21 | `PlayPage` | `Run` |
| `src/ArcadeMania.Core/Catalog/GameCatalog.cs` | 69 | `GameCatalog` | `Query` |

**Example from this repo**

```csharp
            _overlayTitle, _overlayText,
            Btn("▶ Play again", Restart, primary: true),
            Btn("⏭ Next game", () => Replace(GameCatalog.All[_entry.Number % GameCatalog.TotalGames])),
            Btn("🎲 Random game", () => Replace(GameCatalog.Random())),
            Btn("◀ Back to games", GoBack)
        }
    }
};
```

**When:** Use random numbers for games, sampling, and shuffles.

**Why:** It gives variety.

**How:**

1. Use `Random.Shared` for games.
2. Use `RandomNumberGenerator` for tokens and keys.
3. Use Fisher–Yates for shuffle.

**Use case in this repo:** `GamePage.GamePage` in `src/ArcadeMania.App/Pages/GamePage.cs` uses this. The class makes random choices.

**Test example**

```csharp
[Fact]
public void GamePage_Shuffle_KeepsAllItems()
{
    // Arrange: create GamePage with test data. Adapt the arguments.
    var sut = new GamePage(/* test dependencies */);

    // Act
    var result = sut.GamePage(/* input */);

    // Assert: the shuffled list has the same items.
    Assert.NotNull(result);
}
```

**Impact:** O(1) per number.

| Pros | Cons |
|------|------|
| Simple | `Random` is not secure |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| HashSet<T> (unique set) | Use it to keep unique values or to check 'is this value present?' fast. |
| Stack<T> (last in, first out) | Use it for undo, back navigation, or depth-first search. |
| PriorityQueue<T,P> (heap) | Use it when you always need the smallest (or highest priority) item next. |
| Sorted collections | Use them when you need items in key order all the time. |
| StringBuilder | Use it when you join many strings in a loop. |
| Sorting (Sort / OrderBy) | Use it to put data in order for display or for binary search. |
| Binary search | Use it to find a value in sorted data. |
| Map / Set (JavaScript) | Use Map/Set for keyed or unique data. |
| Array methods (JavaScript) | Use array methods to transform lists. |
| dict / set / deque (Python) | Use dict/set for O(1) lookups, deque for queues, heapq for priority. |

---

## Reference (general rules)

The rules below apply to all repositories.


This file helps you select the correct data structure and algorithm.
Big-O gives the time cost as the data size (n) increases.

### Select a data structure

| Need | .NET type | Find | Add | Remove |
|------|-----------|------|-----|--------|
| Ordered list, index access | `List<T>` | O(n) | O(1)* | O(n) |
| Fast find by key | `Dictionary<TKey,TValue>` | O(1) | O(1) | O(1) |
| Unique values | `HashSet<T>` | O(1) | O(1) | O(1) |
| Sorted by key | `SortedDictionary<TKey,TValue>` | O(log n) | O(log n) | O(log n) |
| First in, first out | `Queue<T>` | - | O(1) | O(1) |
| Last in, first out | `Stack<T>` | - | O(1) | O(1) |
| Smallest item first | `PriorityQueue<T,TPriority>` | O(1) peek | O(log n) | O(log n) |
| Many threads | `ConcurrentDictionary`, `Channel<T>` | O(1) | O(1) | O(1) |
| Data that does not change | `FrozenDictionary`, `ImmutableArray<T>` | O(1) | - | - |

*Amortized.

### Rules

1. Use `Dictionary` or `HashSet` when you search by key in a loop.
2. Do not call `List.Contains()` inside a loop on large data. This gives O(n²).
3. Set the capacity when you know the size: `new List<T>(count)`.
4. Use `Span<T>` and `Memory<T>` to process slices without copies.
5. Use `StringBuilder` to join many strings in a loop.

### Common algorithms

| Problem | Algorithm | Cost |
|---------|-----------|------|
| Sort | `Array.Sort` / `List.Sort` (introsort) | O(n log n) |
| Search in sorted data | Binary search (`Array.BinarySearch`) | O(log n) |
| Shortest path, no weights | Breadth-first search | O(V + E) |
| Shortest path, weights | Dijkstra with `PriorityQueue` | O((V + E) log V) |
| Dependency order | Topological sort | O(V + E) |
| Repeated sub-problems | Dynamic programming with a cache | depends |
| Range sums | Prefix sum array | O(1) per query |
| Window over a sequence | Sliding window, two pointers | O(n) |

### Database rules

1. Add an index for each column in a frequent `WHERE` or `JOIN`.
2. Do not run a query inside a loop (N+1 problem).
3. Use paging for large lists.
4. Select only the columns that you need.

### Checklist

1. You know the Big-O cost of each loop on large data.
2. Lookups by key use a hash-based type.
3. Queries use indexes and paging.

