<p align="center">
	<a href="README.md"><img src="https://img.shields.io/badge/Espa%C3%B1ol-30363D?style=for-the-badge" alt="Leer en español" /></a>
	<a href="README.en.md"><img src="https://img.shields.io/badge/English-238636?style=for-the-badge" alt="English (current language)" /></a>
</p>

<p align="center">
	<img src="docs/images/logo.svg" alt="HashVerifier logo" width="140" />
</p>

<h1 align="center">HashVerifier</h1>

<p align="center">
	<a href="https://github.com/FranciscoFdez05/HashVerifier/releases/latest"><img src="https://img.shields.io/badge/version-2.2.0-3DDC97" alt="Version 2.2.0" /></a>
	<a href="https://github.com/FranciscoFdez05/HashVerifier/actions/workflows/ci.yml"><img src="https://img.shields.io/github/actions/workflow/status/FranciscoFdez05/HashVerifier/ci.yml?branch=master&label=CI&logo=github" alt="CI status" /></a>
	<a href="LICENSE"><img src="https://img.shields.io/badge/license-MIT-blue" alt="MIT license" /></a>
</p>

<p align="center">
	<img src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4" alt="Windows 10 and 11" />
	<img src="https://img.shields.io/badge/architecture-x64%20%7C%20x86%20%7C%20ARM64-6E7681" alt="x64, x86 and ARM64 architectures" />
	<img src="https://img.shields.io/badge/.NET-10-512BD4" alt=".NET 10" />
</p>

HashVerifier calculates and verifies file checksums, so you can confirm that a download or a copy has not been altered or damaged. It is for anyone who wants to check files from a Windows app or from the command line, in scripts and CI.

<p align="center">
	<img src="assets/preview.en.png" alt="HashVerifier main window" width="840" />
</p>

## ✨ Features ✨

- **20 algorithms**, with SHA-256 as the default:

| Family | Algorithms |
|---|---|
| SHA-2 | SHA-224, SHA-256, SHA-384, SHA-512, SHA-512/224, SHA-512/256 |
| SHA-3 | SHA3-224, SHA3-256, SHA3-384, SHA3-512 |
| BLAKE | BLAKE2s-256, BLAKE2b-256, BLAKE2b-512, BLAKE3 |
| Other | SM3, Whirlpool |
| Legacy | SHA-1, RIPEMD-160, MD5, CRC32 |

- **Large files without freezing:** hashing runs in the background, with a progress bar and a **Cancel** button.
- **Several hash formats:** a bare hash, `sha256:…`, or a line from a `SHA256SUMS` file, either GNU (`hash  file`) or BSD (`SHA256 (file) = hash`).
- **Algorithm detection** from the name or length of the expected hash.
- **Drag and drop** files onto the window, or open them with `HashVerifier.exe <file>`.
- **English and Spanish interface**, following the system language, with a selector in the window.
- **Light and dark themes**, following Windows, with a button to switch.
- **Updates from the window:** it tells you when there is a new version on GitHub and installs it if you confirm.
- **Command-line tool** that reads and writes the `sha256sum` format.

## 🖥 Requirements

**To use it**

- Windows 10 or 11, 64-bit (x64), 32-bit (x86) or ARM64.
- No need to install .NET: it is included in the executables.
- SHA3-256, SHA3-384 and SHA3-512 depend on the system: Windows 11 build 25324 or later. On other versions, the window does not list them.

**To build it**

- Windows and the [.NET 10 SDK](https://dotnet.microsoft.com/download) (10.0.100 or a later 10.0 version).
- Optional: Visual Studio 2026 (18.0) or later to open `HashVerifier.sln`.

## 📦 Installation guide ⚙

Download the files from the [latest release](https://github.com/FranciscoFdez05/HashVerifier/releases/latest). Choose `win-x64` for most PCs (64-bit AMD or Intel), `win-x86` for 32-bit Windows, or `win-arm64` for ARM devices.

| Download | File name ends in | What it is |
|---|---|---|
| Installer | `-setup.exe` | App and command-line tool, with a Start menu shortcut and an uninstaller |
| Portable | `-portable.exe` | The app in a single file that runs from any folder or USB drive |
| Command line | Starts with `hashverifier-cli-` | The command-line tool on its own |

### Installer

1. Download `HashVerifier-2.2.0-win-x64-setup.exe`.
2. Open it and follow the steps. It does not need administrator rights if you install it just for yourself.
3. Tick the desktop icon if you want one.
4. Open HashVerifier from the Start menu.

### Portable

1. Download `HashVerifier-2.2.0-win-x64-portable.exe`.
2. Save it wherever you like and open it.

### Command line

1. Download `hashverifier-cli-2.2.0-win-x64.exe`.
2. Rename it to `hashverifier-cli.exe`.
3. Run it from its folder with `.\hashverifier-cli.exe`, or add the folder to your `PATH`. The installer does not change the `PATH` either.

### Build from source

```powershell
git clone https://github.com/FranciscoFdez05/HashVerifier.git
cd HashVerifier
./scripts/build.ps1
dotnet run --project src/HashVerifier.App
```

`build.ps1` restores, builds and runs the tests. With `-Publish` it also creates the executables and the installer in `artifacts`.

## 📋 User guide 🕹

### Calculate a hash

1. Choose the **Hash algorithm**.
2. Select a file with **Browse…** or drag it onto **Generate hash**.
3. Click **Calculate**. The hash appears in the window and is copied to the clipboard.

### Verify a file

1. Select the file with **Browse…** or drag it onto **Verify file**.
2. Type the expected hash or use **Paste**. If it belongs to another algorithm, HashVerifier switches to it.
3. Click **Verify**. The result is green if the hashes match and red if they do not.

### Settings

| Setting | Default | Options |
|---|---|---|
| **Hash algorithm** | SHA-256 | Those supported by the system |
| **Language** | The system language; English if it is not Spanish | English, Español |
| **Theme** | The Windows theme | Light, dark |

Settings are not saved when you close the window.

### Command-line tool

| Command | What it does |
|---|---|
| `hash <file>...` | Prints the hash of each file |
| `verify <file> <hash>` | Compares a file with an expected hash |
| `check <checksum-file>` | Verifies every entry of a checksum file |
| `algorithms` | Lists the algorithms |
| `licenses` | Shows the license and third-party notices |

```powershell
hashverifier-cli hash backup.zip
hashverifier-cli hash backup.zip -a blake3
hashverifier-cli verify backup.zip sha256:3b6395f4c57e214c81c4347a499ced9df5a45aef494dbd076a302a96dc9aa3ec
hashverifier-cli check SHA256SUMS
```

`-a` chooses the algorithm. Without it, `hash` uses SHA-256, while `verify` and `check` infer it from the hash. Exit codes are `0` (success), `1` (mismatch) and `2` (error). Messages are in English.

### Limitations

- CRC32, MD5 and SHA-1 are not collision-resistant: they are there to check older checksums. Use SHA-256 or stronger when you can.
- Several algorithms share a length. A bare 64-character hash is taken as SHA-256 unless you select another one first, such as BLAKE3.
- The window works with one file at a time. If you drop several, it uses the first.

### Common problems

| Problem | Solution |
|---|---|
| Windows shows a warning when you open the program | The executables are not digitally signed. Compare their hash with the release's `SHA256SUMS` file |
| A hash that should be right does not match | Check the algorithm; it may be another one of the same length |
| "The expected hash is not valid hexadecimal" | Copy the whole hash, with no extra text |
| SHA-3 algorithms are missing from the list | Your version of Windows does not support them |
| Error reading the file | Close it in any program that is using it and check its permissions |
| The update fails | Check your connection and that you can write to the folder of the portable version, or download the new version by hand |

### Documentation

- [Full documentation](DOCUMENTATION.en.md)
- [Changelog](CHANGELOG.md)

## 🤝 Contributing 🤝

1. Fork the repository.
2. Create a branch: `git checkout -b feature/new-feature`.
3. Make your changes and check that `./scripts/build.ps1` finishes without errors. It treats warnings as errors and runs the tests.
4. Commit, push the branch and open a pull request.

To report a bug, open an [issue](https://github.com/FranciscoFdez05/HashVerifier/issues).

### Publishing a release

1. Update `<Version>` in `Directory.Build.props`, the version badge and the file names in both READMEs, and add the `## X.Y.Z - YYYY-MM-DD` section to `CHANGELOG.md`.
2. Push a `vX.Y.Z` tag. CI builds the three architectures and creates a draft release.
3. Review the draft and publish it by hand.

## 📜 License

HashVerifier is released under the [MIT license](LICENSE). It includes BouncyCastle.Cryptography and .NET components, whose notices are in [THIRD-PARTY-NOTICES.txt](THIRD-PARTY-NOTICES.txt).

---

<p align="center">Developed with ❤ by <a href="https://github.com/FranciscoFdez05">Francisco</a></p>
