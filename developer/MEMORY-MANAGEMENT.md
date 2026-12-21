# Memory Management: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| using / await using | 6 | `src/ArcadeMania.App/App.cs` |
| Event subscriptions (+=) | 72 | `src/ArcadeMania.App/App.cs` |
| Large byte arrays | 2 | `src/ArcadeMania.Core/Security/Security.cs` |
| Timers | 2 | `src/ArcadeMania.App/Pages/GamePage.cs` |

## Found in this repository

### using / await using

Found **6** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 38 | `App` | `VerifyIntegrityAsync` |
| `src/ArcadeMania.Core/Security/Security.cs` | 21 | `AesGcmCrypto` | `Encrypt` |
| `tools/ArcadeMania.Shots/Program.cs` | 26 | `Program` | `Run` |

**Example from this repo**

```csharp
try
{
    if (!await FileSystem.AppPackageFileExistsAsync("integrity.json")) return;
    await using var s = await FileSystem.OpenAppPackageFileAsync("integrity.json");
    var manifest = await JsonSerializer.DeserializeAsync<Dictionary<string, string>>(s) ?? new();
    var (ok, failed) = IntegrityVerifier.Verify(AppContext.BaseDirectory, manifest);
    if (ok) return;
    var page = Current?.Windows.FirstOrDefault()?.Page;
```

**When:** Use it for each disposable object with a short life.

**Why:** It disposes the object even if an exception occurs.

**How:**

1. Write `using var x = ...;`.
2. Use `await using` for `IAsyncDisposable`.

**Use case in this repo:** `App.VerifyIntegrityAsync` in `src/ArcadeMania.App/App.cs` uses this. The method releases resources at the end of scope.

**Test example**

```csharp
[Fact]
public void VerifyIntegrityAsync_Run_ReleasesStream()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = App.VerifyIntegrityAsync(/* input */);

    // Assert: the stream is closed after the call.
    Assert.NotNull(result);
}
```

**Impact:** No leaks.

| Pros | Cons |
|------|------|
| Automatic cleanup | None |

### Event subscriptions (+=)

Found **72** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 13 | `App` | `App` |
| `src/ArcadeMania.App/Pages/BasePage.cs` | 54 | `BasePage` | `Btn` |
| `src/ArcadeMania.App/Pages/GameListPage.cs` | 26 | `GameListPage` | `GameListPage` |

**Example from this repo**

```csharp
    public App()
    {
        // The app must never crash: log and swallow anything that escapes.
        AppDomain.CurrentDomain.UnhandledException += (_, e) => System.Diagnostics.Debug.WriteLine($"Unhandled: {e.ExceptionObject}");
        TaskScheduler.UnobservedTaskException += (_, e) => e.SetObserved();
#if ANDROID
        Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (_, e) => e.Handled = true;
#endif
```

**When:** Use events to react to changes.

**Why:** A subscription keeps the subscriber alive.

**How:**

1. Subscribe with `+=`.
2. Unsubscribe with `-=` in `Dispose`, `OnDisappearing`, or `OnNavigatedFrom`.

**Use case in this repo:** `App.App` in `src/ArcadeMania.App/App.cs` uses this. The class listens to an event.

**Test example**

```csharp
[Fact]
public void App_AfterDispose_HandlerNotCalled()
{
    // Arrange: create App with test data. Adapt the arguments.
    var sut = new App(/* test dependencies */);

    // Act
    var result = sut.App(/* input */);

    // Assert: the handler is not called after the subscriber is disposed.
    Assert.NotNull(result);
}
```

**Impact:** Missing `-=` causes leaks on pages that open many times.

| Pros | Cons |
|------|------|
| Decoupled | Leak risk |

### Large byte arrays

Found **2** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 18 | `AesGcmCrypto` | `Encrypt` |

**Example from this repo**

```csharp
public static byte[] Encrypt(ReadOnlySpan<byte> plain, ReadOnlySpan<byte> key)
{
    if (key.Length != KeySize) throw new CryptographicException("AES-256 key must be 32 bytes.");
    var output = new byte[NonceSize + TagSize + plain.Length];
    var nonce = output.AsSpan(0, NonceSize);
    RandomNumberGenerator.Fill(nonce);
    using var aes = new AesGcm(key, TagSize);
    aes.Encrypt(nonce, plain, output.AsSpan(NonceSize + TagSize), output.AsSpan(NonceSize, TagSize));
```

**When:** Avoid large `byte[]` allocations in loops.

**Why:** Arrays of 85 KB or more go to the Large Object Heap.

**How:**

1. Stream the data.
2. Use `ArrayPool<byte>` for temporary buffers.

**Use case in this repo:** `AesGcmCrypto.Encrypt` in `src/ArcadeMania.Core/Security/Security.cs` uses this. The class creates byte buffers.

**Test example**

```csharp
[Fact]
public void Encrypt_BufferSize_IsBounded()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = AesGcmCrypto.Encrypt(/* input */);

    // Assert: the buffer size is under the limit.
    Assert.NotNull(result);
}
```

**Impact:** LOH allocations cause long GCs.

| Pros | Cons |
|------|------|
| Simple | GC pressure |

### Timers

Found **2** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Pages/GamePage.cs` | 21 | `GamePage` | `Run` |
| `src/ArcadeMania.App/Platforms/Windows/WinPlatform.cs` | 87 | `GamepadPoller` | `Run` |

**Example from this repo**

```csharp
readonly Label _overlayTitle = new(), _overlayText = new();
readonly Grid _touchPad;
readonly Button _pauseBtn;
IDispatcherTimer? _timer;
readonly Stopwatch _clock = new();
bool _paused, _reported;
int _frames; double _fpsT; int _fps;
```

**When:** Stop and dispose each timer when the owner closes.

**Why:** A running timer keeps its target alive.

**How:**

1. Create the timer.
2. Stop and dispose it in `Dispose` or when the page closes.

**Use case in this repo:** `GamePage.Run` in `src/ArcadeMania.App/Pages/GamePage.cs` uses this. The class runs periodic work.

**Test example**

```csharp
[Fact]
public void Run_Dispose_StopsTimer()
{
    // Arrange: create GamePage with test data. Adapt the arguments.
    var sut = new GamePage(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: the timer does not fire after Dispose.
    Assert.NotNull(result);
}
```

**Impact:** Leak and CPU use if not stopped.

| Pros | Cons |
|------|------|
| Periodic work | Leak risk |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| IDisposable implementations | Use it when a class holds a stream, a connection, a timer, or a native handle. |
| HttpClient creation | Create HttpClient through `IHttpClientFactory` or keep one static instance. |
| Static mutable collections | Avoid static collections that grow. |
| ArrayPool / buffer reuse | Use it for large temporary buffers in hot paths. |
| Streams | Use streams for files and large data. |
| GC.Collect calls | Do not call GC.Collect in normal code. |

---

## Reference (general rules)

The rules below apply to all repositories.


.NET uses a garbage collector (GC) to release managed memory.
You must still release unmanaged resources and stop memory leaks.

### How the GC works

1. The GC puts new objects in generation 0.
2. Objects that stay alive move to generation 1 and then to generation 2.
3. Objects of 85,000 bytes or more go to the Large Object Heap (LOH).
4. A generation 2 collection takes more time. Keep long-life objects to a minimum.

### Release resources

1. Use `using` or `await using` for each `IDisposable` or `IAsyncDisposable` object.
2. Implement `IDisposable` if your class holds a stream, a connection, or a native handle.
3. Do not write a finalizer unless you hold a native handle directly. Use `SafeHandle`.

```csharp
await using var connection = new SqlConnection(connectionString);
await connection.OpenAsync(ct);
```

### Stop memory leaks

1. Unsubscribe from events when the subscriber closes.
2. Stop and dispose timers when the page or service stops.
3. Do not keep large objects in `static` fields.
4. Set a size limit and an expiry on each cache.
5. Use `IHttpClientFactory`. Do not create a new `HttpClient` for each call.
6. In MAUI and Blazor, release handlers in `OnDisappearing` or `Dispose`.

### Reduce allocations

1. Use `Span<T>`, `stackalloc`, and `ArrayPool<T>` in hot paths.
2. Use `StringBuilder` to join strings in loops.
3. Use `struct` only for small values (16 bytes or less).
4. Use `ValueTask` for async methods that often finish at once.
5. Stream large files. Do not load the full file into memory.

### Mobile rules (MAUI and Android)

1. Resize images before you show them.
2. Release bitmaps and media players when the screen closes.
3. Test on a low-memory device.

### Diagnose

1. Use `dotnet-counters` to watch GC and memory.
2. Use `dotnet-gcdump` or the Visual Studio memory profiler to find leaks.
3. Compare two snapshots. Look for objects that increase in count.

### Checklist

1. Each `IDisposable` object is disposed.
2. Each event subscription has an unsubscribe.
3. Each cache has a size limit.
4. Large files are streamed.

