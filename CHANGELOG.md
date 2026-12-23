# Changelog

## 2.1.0

### Added
- 12 more algorithms: CRC32, SHA-224, SHA-512/224, SHA-512/256, SHA3-224, BLAKE2s-256, BLAKE2b-256, BLAKE2b-512, BLAKE3, RIPEMD-160, Whirlpool and SM3.
- Windows installer (`-setup.exe`) and portable executable (`-portable.exe`).
- Checksum lines with algorithm names such as `SHA512/256 (file) = …`, `BLAKE2b (file) = …` and `RMD160 (file) = …` are recognized.

### Changed
- Algorithms are listed by family, with the legacy ones at the end.
- Hashes are shown in the same font as the rest of the window.
