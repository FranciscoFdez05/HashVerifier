# HashVerifier documentation

Technical reference for the project, for version 2.2.0. To install it and get started, see the [README](README.en.md). [Leer en español](DOCUMENTACION.md).

- [Architecture](#architecture)
- [Algorithms](#algorithms)
- [Checksum formats](#checksum-formats)
- [Desktop app](#desktop-app)
- [Command line](#command-line)
- [HashVerifier.Core API](#hashverifiercore-api)
- [Project configuration](#project-configuration)
- [Building](#building)
- [Tests](#tests)
- [Installer](#installer)
- [CI and releases](#ci-and-releases)
- [Logo and icons](#logo-and-icons)

## Architecture

The logic lives in a library with no interface. The app and the command-line tool both use it and do not depend on each other.

| Project | Target | Purpose |
|---|---|---|
| `HashVerifier.Core` | `net10.0` | Hashing, algorithm catalogue and checksum parsing |
| `HashVerifier.App` | `net10.0-windows` | Windows Forms app (`HashVerifier.exe`) |
| `HashVerifier.Cli` | `net10.0` | Command line (`hashverifier-cli.exe`) |
| `HashVerifier.Core.Tests` | `net10.0` | Library tests with xUnit |

```text
HashVerifier/
├── .github/workflows/ci.yml      CI and draft releases
├── assets/                       README screenshots
├── docs/images/                  Logo
├── installer/HashVerifier.iss    Inno Setup script
├── scripts/
│   ├── build.ps1                 Build, test and publish
│   ├── generate-icon.py          Generate the logo and the icon
│   └── release-notes.ps1         Extract the notes from CHANGELOG.md
├── src/
│   ├── HashVerifier.App/
│   ├── HashVerifier.Cli/
│   └── HashVerifier.Core/
├── tests/HashVerifier.Core.Tests/
├── Directory.Build.props         Shared settings and version
└── global.json                   SDK version
```

### How a hash is calculated

1. `FileHasher` opens the file for asynchronous, sequential reading. Other programs can read it at the same time, but not write to it.
2. It reads the file in 1 MiB blocks, so memory use does not depend on file size.
3. `StreamingHash` processes each block with the implementation for the chosen algorithm.
4. Progress is reported only when the whole-number percentage changes.
5. The result is compared in constant time with `CryptographicOperations.FixedTimeEquals`.

## Algorithms

The table follows the order used in the app. When several algorithms have the same length, detection picks the first one the system supports.

| Identifier | Name | Characters | Implementation |
|---|---|---|---|
| `sha224` | SHA-224 | 56 | BouncyCastle |
| `sha256` | SHA-256 | 64 | .NET |
| `sha384` | SHA-384 | 96 | .NET |
| `sha512` | SHA-512 | 128 | .NET |
| `sha512-224` | SHA-512/224 | 56 | BouncyCastle |
| `sha512-256` | SHA-512/256 | 64 | BouncyCastle |
| `sha3-224` | SHA3-224 | 56 | BouncyCastle |
| `sha3-256` | SHA3-256 | 64 | .NET, if the system supports it |
| `sha3-384` | SHA3-384 | 96 | .NET, if the system supports it |
| `sha3-512` | SHA3-512 | 128 | .NET, if the system supports it |
| `blake2s-256` | BLAKE2s-256 | 64 | BouncyCastle |
| `blake2b-256` | BLAKE2b-256 | 64 | BouncyCastle |
| `blake2b-512` | BLAKE2b-512 | 128 | BouncyCastle |
| `blake3` | BLAKE3 | 64 | BouncyCastle |
| `sm3` | SM3 | 64 | BouncyCastle |
| `whirlpool` | Whirlpool | 128 | BouncyCastle |
| `sha1` | SHA-1 | 40 | .NET |
| `ripemd160` | RIPEMD-160 | 40 | BouncyCastle |
| `md5` | MD5 | 32 | .NET |
| `crc32` | CRC32 | 8 | System.IO.Hashing |

- SHA-1, MD5 and CRC32 are flagged as not collision-resistant: the window warns you when you select them, and `algorithms` says so.
- CRC32 is the IEEE 802.3 variant, the one used in ZIP files, shown in big-endian order.
- Names are accepted regardless of case and separators: `sha256`, `SHA-256` and `Sha_256` are equivalent.
- The aliases `BLAKE2b` (BLAKE2b-512), `BLAKE2s` (BLAKE2s-256) and `RMD160` (RIPEMD-160) are also accepted.

## Checksum formats

| Format | Example |
|---|---|
| Bare hash, with or without spaces | `e3b0c442 98fc1c14 …` |
| GNU, text or binary | `e3b0c442…  file.iso` · `e3b0c442… *file.iso` |
| BSD or `--tag` | `SHA256 (file.iso) = e3b0c442…` |
| Prefixed | `sha256:e3b0c442…` |

The hash must be hexadecimal, in upper or lower case. If you paste several lines, only the first non-empty one is used.

## Desktop app

- **Initial file:** `HashVerifier.exe <file>` fills in the **Generate hash** field, but does not start calculating. This makes it work with **Open with** and **Send to**.
- **Paths:** quoted paths are accepted, such as those copied from File Explorer.
- **Drag and drop:** each group fills in its own field. If you drop several files, the first one is used.
- **While calculating:** only **Cancel** stays active. Closing the window also cancels.
- **Clear** empties the fields, the result and the progress; it does not change the algorithm, the language or the theme.
- **Licenses** shows the license and third-party notices, which are embedded in the executable.
- **GitHub** opens the author's profile in the browser.
- **Settings:** none are saved. On startup, the algorithm is SHA-256, the language is the system's, or English, and the theme is the Windows one.

### Choosing the algorithm when verifying

1. If the hash fits the selected algorithm and does not name another, the selected one is used.
2. If it names another supported algorithm and the length is right, the app switches to that one.
3. Otherwise it switches to the first algorithm with that length.
4. If none has it, a warning is shown and nothing is calculated.

### Themes

The colors are in `src/HashVerifier.App/Theming/Palette.cs`, with a light palette, a dark one and another for Windows contrast themes. The controls in that folder paint themselves with the active palette, which `Theme.Apply` passes on to the whole window. Warnings and the file picker belong to Windows and do not follow the chosen theme.

### Updates

When the window opens, or when you click **Check for updates**, the app downloads the `SHA256SUMS` of the latest published release. Its file names give the version. The GitHub API is not used because it limits requests per IP address. If the automatic check fails, nothing is shown.

Once you confirm, it downloads the file for the same architecture and checks its SHA-256. If it does not match, the file is deleted. Then:

- **Installed** (there is an `unins000.exe` next to the program): it runs the installer with `/SILENT /RELAUNCH=1`, which also updates the command-line tool and reopens the app.
- **Portable:** it renames the current executable to `.old`, puts the new one in its place under the same name and opens it. The new version deletes the `.old` file.
- **Development build:** it only offers to open the release page.

The SHA-256 detects damaged downloads, but it does not replace a digital signature: it is published in the same release as the files. The standalone command-line tool does not update itself. A release without `SHA256SUMS`, or with other file names, prevents updating.

### Text and languages

The text is in `src/HashVerifier.App/Resources`: `Strings.resx` (English, the default) and `Strings.es.resx` (Spanish). To add a language, create its `Strings.<code>.resx` and include it in `LanguageOption.All` in `MainForm.cs` and in `SatelliteResourceLanguages` in `Directory.Build.props`.

## Command line

```text
hashverifier-cli hash <file>... [-a <algorithm>]
hashverifier-cli verify <file> <hash> [-a <algorithm>]
hashverifier-cli check <checksum-file> [-a <algorithm>]
hashverifier-cli algorithms
hashverifier-cli licenses
```

| Option | Purpose |
|---|---|
| `-a`, `--algorithm` | Chooses the algorithm |
| `-h`, `--help` | Shows the help |
| `-v`, `--version` | Shows the version |

| Code | Meaning |
|---|---|
| `0` | Success |
| `1` | A hash does not match |
| `2` | Usage or read error, or cancelled with Ctrl+C |

- `hash` prints `hash  file`, the `sha256sum` format. If one file fails, it carries on with the rest and exits with `2`.
- `verify` and `check` use, in this order, the algorithm given with `-a`, the one named by the hash, and the one that matches its length.
- With `check`, a GNU file for BLAKE3, or any algorithm that shares its length with a more common one, needs `-a`. For example: `check B3SUMS -a blake3`.
- `check` looks for the files in the folder of the checksum file. It skips empty lines and those starting with `#`; a line without a file name counts as an error.
- The `check` summary and the errors go to standard error. If there are both errors and mismatches, the exit code is `2`.
- If the checksum file itself does not exist, `check` ends with an unhandled .NET exception, not with exit code `2`.

## HashVerifier.Core API

The library is not published as a package; it is used through a project reference.

| Type | Purpose |
|---|---|
| `FileHasher` | `ComputeAsync` hashes a file or a `Stream`; `VerifyAsync` compares it with the expected hash |
| `HashAlgorithms` | Catalogue: `All`, `Supported`, `Default`, `Get`, `TryParse`, `WithHexLength`, `IsKnownHexLength` |
| `HashAlgorithmInfo` | Details of an algorithm: identifier, name, size and support |
| `HashAlgorithmKind` | Enumeration of the algorithms |
| `ChecksumEntry` | `TryParse` reads a hash in any of the supported formats |
| `HashText` | Hexadecimal conversion, validation and comparison |
| `LicenseTexts` | License and notices embedded in the library |
| `UpdateClient` | Finds the latest release, and downloads and verifies its files |
| `ReleaseInfo` | Version and files of a release |

```csharp
using HashVerifier.Core;

if (ChecksumEntry.TryParse("sha256:3b6395f4…", out var expected))
{
    var (actual, isMatch) = await FileHasher.VerifyAsync("backup.zip", HashAlgorithmKind.Sha256, expected.Hash);
    Console.WriteLine($"{HashText.ToHex(actual)} {isMatch}");
}
```

`ComputeAsync` and `VerifyAsync` accept an `IProgress<double>` from 0 to 1 and a `CancellationToken`. They throw `PlatformNotSupportedException` if the system does not support the algorithm.

To add an algorithm, include it in `HashAlgorithmKind`, in `HashAlgorithms.All` and, if .NET does not provide it, in `StreamingHash.Create`. The command-line help and the tests need updating too.

## Project configuration

| File | Contents |
|---|---|
| `Directory.Build.props` | Version, metadata, languages and shared build rules. Warnings are errors |
| `global.json` | SDK 10.0.100, or the latest installed 10.0 version (`latestFeature`) |
| `.editorconfig` | Code style |

| Dependency | Version | Use |
|---|---|---|
| `BouncyCastle.Cryptography` | 2.6.2 | Algorithms that .NET does not include |
| `System.IO.Hashing` | 10.0.0 | CRC32 |
| `xunit` | 2.9.2 | Tests |

## Building

```powershell
./scripts/build.ps1
./scripts/build.ps1 -Publish -Runtime win-arm64
```

| Parameter | Default | Purpose |
|---|---|---|
| `-Configuration` | `Release` | `Debug` or `Release` |
| `-Publish` | Off | Creates the executables and the installer |
| `-Runtime` | `win-x64` | `win-x64`, `win-x86` or `win-arm64` |
| `-SkipTests` | Off | Skips the tests |

With `-Publish`, the files are placed in `artifacts`:

| File | Contents |
|---|---|
| `HashVerifier-X.Y.Z-<runtime>-setup.exe` | Installer |
| `HashVerifier-X.Y.Z-<runtime>-portable.exe` | Single-file app |
| `hashverifier-cli-X.Y.Z-<runtime>.exe` | Command line |
| `SHA256SUMS` | Hashes of all the files for that version |

The executables include .NET and are not digitally signed. The first time, the script downloads Inno Setup 6.7.3 from NuGet to `artifacts/.tools` and checks its SHA-256; you do not have to install it.

## Tests

```powershell
dotnet test HashVerifier.sln --configuration Release
```

The tests cover the library:

- Known results for the algorithms and the size of each hash.
- Files larger than the read block, progress and cancellation.
- Parsing of the checksum formats and rejection of invalid input.
- Algorithm names and detection.
- Presence of the license and notices.
- Version comparison, file selection and verification of downloads.

The window and the command line have no automated tests.

## Installer

- It installs the app, the command-line tool, the license and the third-party notices.
- By default it installs for the current user, without administrator rights. You can also choose all users.
- It is available in English and Spanish and requires Windows 10 or later.
- It creates the Start menu shortcut; the desktop icon is optional.
- It does not change the `PATH`.
- `AppId` identifies the program for upgrades: it must not be changed.

## CI and releases

`.github/workflows/ci.yml` runs on Windows:

| Event | What it does |
|---|---|
| Push to `master` or pull request against `master` | Builds and runs the tests |
| `v*` tag | Also publishes the three architectures and creates a draft release |

1. Change `<Version>` in `Directory.Build.props`.
2. Add a section to `CHANGELOG.md` with the exact heading `## X.Y.Z - YYYY-MM-DD`. `release-notes.ps1` uses it as the description, together with `.github/release-install.md`, and fails if it is missing.
3. Update the version badge and the file names in the READMEs.
4. Push the commit and then the `vX.Y.Z` tag. It must match `<Version>`: CI requires nine executables with that name plus `SHA256SUMS`.
5. Review the draft on GitHub and publish it.

To preview the notes for a version:

```powershell
./scripts/release-notes.ps1 -Version 2.2.0 -OutFile notes.md
```

## Logo and icons

`scripts/generate-icon.py` generates `docs/images/logo.svg`, `docs/images/logo.png` and `src/HashVerifier.App/Resources/app.ico`. It needs Python and Pillow:

```powershell
pip install pillow
python scripts/generate-icon.py
```
