# Security: ArcadeMania

This file uses code from branch `main` of this repository.
The generator scanned the code and found the examples below. Each example shows where, when, why, how, a test, the impact, and the pros and cons.
All text uses ASD-STE100 Simplified Technical English.

Code files scanned: 30. Languages: .cs (29), .xaml (1).

## Summary

| Item | Found | Main file |
|------|-------|-----------|
| AES-GCM / AES encryption | 2 | `src/ArcadeMania.Core/Security/Security.cs` |
| Secure random | 2 | `src/ArcadeMania.Core/Security/Security.cs` |
| Encrypted config values (enc:) | 9 | `src/ArcadeMania.Core/Security/Security.cs` |
| Secure storage (MAUI / DPAPI) | 7 | `src/ArcadeMania.App/Services/AppServices.cs` |
| Integrity check (anti-tamper) | 11 | `src/ArcadeMania.App/App.cs` |

## Found in this repository

### AES-GCM / AES encryption

Found **2** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 21 | `AesGcmCrypto` | `Encrypt` |

**Example from this repo**

```csharp
    var output = new byte[NonceSize + TagSize + plain.Length];
    var nonce = output.AsSpan(0, NonceSize);
    RandomNumberGenerator.Fill(nonce);
    using var aes = new AesGcm(key, TagSize);
    aes.Encrypt(nonce, plain, output.AsSpan(NonceSize + TagSize), output.AsSpan(NonceSize, TagSize));
    return output;
}
```

**When:** Use AES-256-GCM to encrypt stored or sensitive data.

**Why:** GCM gives secrecy and tamper detection.

**How:**

1. Use a 256-bit key from a secure source.
2. Use a new 12-byte nonce for each encryption.
3. Store nonce + tag + ciphertext together.

**Use case in this repo:** `AesGcmCrypto.Encrypt` in `src/ArcadeMania.Core/Security/Security.cs` uses this. The class encrypts data.

**Test example**

```csharp
[Fact]
public void Encrypt_EncryptDecrypt_RoundTrip()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = AesGcmCrypto.Encrypt(/* input */);

    // Assert: decrypt(encrypt(x)) equals x, and a changed byte fails.
    Assert.NotNull(result);
}
```

**Impact:** Data at rest is protected.

| Pros | Cons |
|------|------|
| Strong, fast | Key management is your job |
| Built into .NET |  |

### Secure random

Found **2** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 13 | `AesGcmCrypto` | `Run` |

**Example from this repo**

```csharp
{
    public const int KeySize = 32, NonceSize = 12, TagSize = 16;

    public static byte[] NewKey() => RandomNumberGenerator.GetBytes(KeySize);

    public static byte[] Encrypt(ReadOnlySpan<byte> plain, ReadOnlySpan<byte> key)
    {
        if (key.Length != KeySize) throw new CryptographicException("AES-256 key must be 32 bytes.");
```

**When:** Use it for tokens, keys, salts, and nonces.

**Why:** `Random` is predictable.

**How:**

1. Call `RandomNumberGenerator.GetBytes(n)`.

**Use case in this repo:** `AesGcmCrypto.Run` in `src/ArcadeMania.Core/Security/Security.cs` uses this. The class makes secure random values.

**Test example**

```csharp
[Fact]
public void Run_Tokens_AreUnique()
{
    // Arrange: create AesGcmCrypto with test data. Adapt the arguments.
    var sut = new AesGcmCrypto(/* test dependencies */);

    // Act
    var result = sut.Run(/* input */);

    // Assert: two tokens are different.
    Assert.NotNull(result);
}
```

**Impact:** Tokens cannot be guessed.

| Pros | Cons |
|------|------|
| Secure | Slower than Random |

### Encrypted config values (enc:)

Found **9** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.Core/Security/Security.cs` | 40 | `AesGcmCrypto` | `Decrypt` |
| `tests/ArcadeMania.Tests/StartupAndGameTests.cs` | 92 | `SecurityTests` | `ConfigProtector_handles_enc_and_plain_values` |

**Example from this repo**

```csharp
    public static string DecryptString(string b64, ReadOnlySpan<byte> key) => Encoding.UTF8.GetString(Decrypt(Convert.FromBase64String(b64), key));
}

/// <summary>Config values prefixed "enc:" are AES-256-GCM ciphertext; the key comes from the
/// ARCADEMANIA_MASTER_KEY environment variable (base64, 32 bytes) and is never committed. Plain values pass through (dev).</summary>
public static class ConfigProtector
{
    public const string Prefix = "enc:", KeyEnvVar = "ARCADEMANIA_MASTER_KEY";
```

**When:** Use `enc:` values for each secret in config.

**Why:** Plain secrets in the repo can leak.

**How:**

1. Encrypt the value with AES-256-GCM.
2. Store it as `enc:<base64>`.
3. Supply the key in an environment variable.

**Use case in this repo:** `AesGcmCrypto.Decrypt` in `src/ArcadeMania.Core/Security/Security.cs` uses this. Config secrets are encrypted.

**Test example**

```csharp
[Fact]
public void Decrypt_EncValue_IsDecrypted()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = AesGcmCrypto.Decrypt(/* input */);

    // Assert: an enc: value is decrypted at startup.
    Assert.NotNull(result);
}
```

**Impact:** A leaked repo does not leak secrets.

| Pros | Cons |
|------|------|
| Safe repo | Key must be supplied at runtime |

### Secure storage (MAUI / DPAPI)

Found **7** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/Services/AppServices.cs` | 5 | `AppServices` | `Run` |
| `src/ArcadeMania.Core/Security/Security.cs` | 63 | `ConfigProtector` | `Unprotect` |

**Example from this repo**

```csharp
namespace ArcadeMania.App.Services;

/// <summary>Per-install AES-256 key held in the OS keystore (Android Keystore / Windows DPAPI / iOS Keychain).</summary>
public sealed class SecureStorageKeyProvider : IKeyProvider
{
    const string Name = "arcademania.save.key.v1";
    byte[]? _cached;
```

**When:** Use the OS secure store for tokens and keys on devices.

**Why:** The OS protects them with hardware keys.

**How:**

1. Use `SecureStorage.SetAsync`.
2. Handle the case when the store is empty.

**Use case in this repo:** `AppServices.Run` in `src/ArcadeMania.App/Services/AppServices.cs` uses this. The app stores secrets in the OS store.

**Test example**

```csharp
[Fact]
public void Run_StoredValue_IsReadBack()
{
    // Arrange: prepare the input. Adapt the arguments.

    // Act
    var result = AppServices.Run(/* input */);

    // Assert: a stored value can be read back.
    Assert.NotNull(result);
}
```

**Impact:** Device theft does not expose secrets easily.

| Pros | Cons |
|------|------|
| OS protection | Platform differences |

### Integrity check (anti-tamper)

Found **11** time(s) in this branch.

**Where (in this repo)**

| File | Line | Class | Method |
|------|------|-------|--------|
| `src/ArcadeMania.App/App.cs` | 26 | `App` | `CreateWindow` |
| `src/ArcadeMania.Core/Security/Security.cs` | 171 | `IntegrityVerifier` | `Run` |
| `tests/ArcadeMania.Tests/StartupAndGameTests.cs` | 137 | `SecurityTests` | `Integrity_verifier_detects_modified_file` |

**Example from this repo**

```csharp
    var root = new NavigationPage(new PlayPage());
    root.SetDynamicResource(NavigationPage.BarBackgroundColorProperty, "Surface");
    var window = new Window(root) { Title = "ArcadeMania", MinimumWidth = 360, MinimumHeight = 560 };
    window.Created += async (_, _) => await VerifyIntegrityAsync();
    return window;
}

/// <summary>Anti-tamper: Release builds ship integrity.json (SHA-256 of every shipped DLL, generated by tools/gen-integrity).
```

**When:** Check the app binaries at startup.

**Why:** It detects modified files.

**How:**

1. Compute the hash of the main assemblies.
2. Compare with the signed value.
3. If the check fails, exit cleanly.

**Use case in this repo:** `App.CreateWindow` in `src/ArcadeMania.App/App.cs` uses this. The app checks itself at startup.

**Test example**

```csharp
[Fact]
public void CreateWindow_ModifiedFile_FailsCheck()
{
    // Arrange: create App with test data. Adapt the arguments.
    var sut = new App(/* test dependencies */);

    // Act
    var result = sut.CreateWindow(/* input */);

    // Assert: a changed file fails the check.
    Assert.NotNull(result);
}
```

**Impact:** Tampered builds do not run.

| Pros | Cons |
|------|------|
| Tamper detection | Must update hashes each release |

## Not used yet in this repository

| Item | Consider it when |
|------|------------------|
| Post-quantum crypto (ML-KEM / ML-DSA) | Use ML-KEM for key exchange and ML-DSA for signatures. |
| Password hashing | Use a slow hash for passwords. |
| Weak hash (MD5 / SHA1) | Do not use MD5 or SHA1 for security. |
| Possible hard-coded secret | Never put a secret in source code. |
| SQL built from strings | Do not build SQL with string joins or interpolation of user input. |
| Authorization | Use it on each endpoint that needs a logged-in user or a role. |
| Rate limiting | Use it on public endpoints. |
| Anti-forgery / HTTPS / HSTS | Use them on each web app. |
| CORS allows any origin | Do not allow any origin on an API with auth. |

---

## Reference (general rules)

The rules below apply to all repositories.


This file gives the security rules for this repository.
Each app must apply these rules before release.

### Encryption

1. Encrypt stored and sensitive data with AES-256-GCM.
2. Use post-quantum cryptography for key exchange and signatures: ML-KEM and ML-DSA (native .NET).
3. Hash passwords with a slow hash (Argon2id or PBKDF2 with a high iteration count).
4. Do not write your own crypto algorithm. Use the .NET `System.Security.Cryptography` types.

### Config secrets

1. Store each secret in config as AES-256-GCM ciphertext with the `enc:` prefix.
2. Supply the decryption key at runtime through an environment variable, user-secrets, or the OS keystore.
3. Do not commit the key to the repository.
4. Let `ConfigProtector` decrypt `enc:` values at startup.

WARNING: Do not commit a plain-text password, API key, or token. If you commit one by mistake, rotate it at once.

### Superadmin account

1. Seed the superadmin account from encrypted config.
2. Do not write the password in source code or in documents.

### Binary protection (DLL locks)

1. Obfuscate release builds.
2. Sign binaries with a strong name and Authenticode, or sign the APK.
3. Use NativeAOT where the platform supports it.
4. Run an integrity check (hash or signature) at startup.
5. If the check fails, stop the app and exit cleanly.

CAUTION: Do not use self-destruct or self-delete code. It can damage user devices and break store rules.

### Web and API rules

1. Validate all input on the server.
2. Use parameterized queries. Do not build SQL from strings.
3. Encode output to stop cross-site scripting (XSS).
4. Use anti-forgery tokens on forms.
5. Turn on rate limiting.
6. Add bot protection on public forms.
7. Use HTTPS only. Turn on HSTS.
8. Give each user the minimum permissions (role-based access control).
9. Do not put personal data in URLs.
10. Log security events. Do not log secrets or personal data.

### Dependencies

1. Run `dotnet list package --vulnerable` before each release.
2. Update packages that have known vulnerabilities.
3. Prefer in-house code to packages with license limits.

### Checklist

1. Sensitive data uses AES-256-GCM.
2. No secrets are in the repository.
3. Binaries are signed and checked at startup.
4. Input is validated. Queries are parameterized.
5. Rate limiting and anti-forgery are on.

