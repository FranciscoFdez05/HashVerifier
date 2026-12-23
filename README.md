[🇪🇸 Español](docs/README-ESP.md) | [🇬🇧 English](README.md)

<p align="center">
  <img src="docs/images/logo.png" alt="HashVerifier" width="128">
</p>

<h1 align="center">HashVerifier</h1>

<p align="center">
  <a href="https://github.com/FranciscoFdez05/HashVerifier/releases/latest"><img src="https://img.shields.io/github/v/release/FranciscoFdez05/HashVerifier?label=version" alt="Latest version"></a>
  <a href="https://github.com/FranciscoFdez05/HashVerifier/actions/workflows/ci.yml"><img src="https://github.com/FranciscoFdez05/HashVerifier/actions/workflows/ci.yml/badge.svg" alt="CI"></a>
  <img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10">
  <img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 | 11">
  <a href="LICENSE"><img src="https://img.shields.io/badge/License-MIT-blue" alt="License: MIT"></a>
</p>

HashVerifier calculates and verifies file checksums so you can confirm that a download or a copy has not been altered or corrupted. It ships as a Windows desktop app and as a command-line tool.

![HashVerifier main window](docs/images/main-en.png)

## ✨ Features

- **Algorithms:** SHA-224/256/384/512, SHA-512/224, SHA-512/256, SHA3-224, SHA3-256/384/512 (when the OS supports them), BLAKE2s-256, BLAKE2b-256/512, BLAKE3, SM3, and Whirlpool, plus the legacy SHA-1, RIPEMD-160, MD5, and CRC32.
- **Responsive with large files:** hashing runs in the background with a progress bar and a **Cancel** button.
- **Accepts whatever the publisher gives you:** a bare hash, `sha256:…`, or a line copied from a `SHA256SUMS` file (GNU `hash  file` or BSD `SHA256 (file) = hash`).
- **Detects the algorithm** from the length or prefix of the expected hash. Several algorithms share a length: a bare 64-character hash is taken as SHA-256 unless you select another one (for example BLAKE3) first.
- **Drag and drop** files onto the window, or open a file with `HashVerifier.exe <file>`.
- **English and Spanish** interface (follows the system language; can be changed from the window).
- **Command-line tool** for scripts and CI, compatible with `sha256sum -c`.

## 📥 Download

Get the latest build from [Releases](https://github.com/FranciscoFdez05/HashVerifier/releases). Everything is self-contained, so you do not need to install .NET.

| Download | File | Description |
| :--- | :--- | :--- |
| **Installer** | `setup.exe` | Start menu shortcut, optional desktop icon, and uninstaller. No administrator rights needed. |
| **Portable** | `portable.exe` | A single file that runs from anywhere, such as a USB drive, without installing. |
| **Command line** | `hashverifier-cli` | The command-line tool on its own. |

Choose `win-x64` for most PCs (64-bit AMD or Intel), `win-x86` for 32-bit Windows, or `win-arm64` for ARM devices.

## 🖥️ Using the app

**Calculate a hash**
1. Choose a **Hash algorithm** (SHA-256 by default).
2. Select a file with **Browse…** or drag it onto the window.
3. Click **Calculate**. The hash is shown and copied to the clipboard.

**Verify a file**
1. Select the file to verify.
2. Paste the expected hash (**Paste** button). If it belongs to a different algorithm, HashVerifier switches to it automatically.
3. Click **Verify**. The result appears in green (match) or red (mismatch).

> CRC32, MD5 and SHA-1 are kept for compatibility with older published checksums, but they are not collision-resistant. Prefer SHA-256 or stronger.

## ⌨️ Command line

```text
hashverifier-cli hash <file>... [-a <algorithm>]        Print the hash of each file
hashverifier-cli verify <file> <hash> [-a <algorithm>]  Compare a file with an expected hash
hashverifier-cli check <checksum-file> [-a <algorithm>] Verify every entry of a *SUMS file
hashverifier-cli algorithms                             List supported algorithms
hashverifier-cli licenses                               Show the license and third-party notices
```

```powershell
hashverifier-cli hash ubuntu.iso                       # SHA-256 by default
hashverifier-cli verify ubuntu.iso sha256:3a98…        # algorithm inferred from the hash
hashverifier-cli check SHA256SUMS                      # same as `sha256sum -c`
```

Exit codes: `0` success, `1` hash mismatch, `2` error.

## 🏗️ Building from source

Requirements: [.NET 10 SDK](https://dotnet.microsoft.com/download) and Windows (for the desktop app).

```powershell
git clone https://github.com/FranciscoFdez05/HashVerifier.git
cd HashVerifier

./scripts/build.ps1                    # restore, build and run tests
./scripts/build.ps1 -Publish           # also create the executables, portable version and installer in ./artifacts
dotnet run --project src/HashVerifier.App
```

You can also open `HashVerifier.sln` in Visual Studio 2022 (17.12+) or later.

## 📁 Project structure

```text
HashVerifier/
├── src/
│   ├── HashVerifier.Core/    # Hashing and checksum parsing (cross-platform library)
│   ├── HashVerifier.App/     # Windows Forms desktop app (English/Spanish resources)
│   └── HashVerifier.Cli/     # Command-line tool
├── tests/
│   └── HashVerifier.Core.Tests/  # xUnit tests
├── installer/               # Inno Setup script for the Windows installer
├── scripts/build.ps1         # Build, test and publish
├── .github/workflows/ci.yml  # CI and automatic releases on v* tags
└── docs/                     # Spanish README and screenshots
```

## 🤝 Contributing

1. Fork the repository.
2. Create a branch (`git checkout -b feature/new-feature`).
3. Make sure `./scripts/build.ps1` passes.
4. Commit, push, and open a Pull Request.

## 📄 License

[MIT](LICENSE)

---

**Developed with ❤️ by [Francisco](https://github.com/FranciscoFdez05)**
