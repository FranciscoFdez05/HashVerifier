using System.Diagnostics.CodeAnalysis;
using System.Security.Cryptography;

namespace HashVerifier.Core;

/// <summary>Catalogue of the hash algorithms known to HashVerifier.</summary>
public static class HashAlgorithms
{
    /// <summary>The algorithm used when the user does not choose one.</summary>
    public const HashAlgorithmKind Default = HashAlgorithmKind.Sha256;

    /// <summary>Other names in common use (<c>b2sum --tag</c>, BSD tools), in normalized form.</summary>
    private static readonly Dictionary<string, HashAlgorithmKind> Aliases = new()
    {
        ["BLAKE2B"] = HashAlgorithmKind.Blake2b_512,
        ["BLAKE2S"] = HashAlgorithmKind.Blake2s_256,
        ["RMD160"] = HashAlgorithmKind.Ripemd160,
    };

    /// <summary>
    /// Every known algorithm, whether or not the platform supports it, grouped by family as shown
    /// to the user. Among algorithms with the same digest length the most common must go first,
    /// because length-based detection picks that one.
    /// </summary>
    public static IReadOnlyList<HashAlgorithmInfo> All { get; } =
    [
        // SHA-2
        new(HashAlgorithmKind.Sha224, "sha224", "SHA-224", null, 28, false),
        new(HashAlgorithmKind.Sha256, "sha256", "SHA-256", HashAlgorithmName.SHA256, 32, false),
        new(HashAlgorithmKind.Sha384, "sha384", "SHA-384", HashAlgorithmName.SHA384, 48, false),
        new(HashAlgorithmKind.Sha512, "sha512", "SHA-512", HashAlgorithmName.SHA512, 64, false),
        new(HashAlgorithmKind.Sha512_224, "sha512-224", "SHA-512/224", null, 28, false),
        new(HashAlgorithmKind.Sha512_256, "sha512-256", "SHA-512/256", null, 32, false),

        // SHA-3
        new(HashAlgorithmKind.Sha3_224, "sha3-224", "SHA3-224", null, 28, false),
        new(HashAlgorithmKind.Sha3_256, "sha3-256", "SHA3-256", HashAlgorithmName.SHA3_256, 32, false),
        new(HashAlgorithmKind.Sha3_384, "sha3-384", "SHA3-384", HashAlgorithmName.SHA3_384, 48, false),
        new(HashAlgorithmKind.Sha3_512, "sha3-512", "SHA3-512", HashAlgorithmName.SHA3_512, 64, false),

        // BLAKE
        new(HashAlgorithmKind.Blake2s_256, "blake2s-256", "BLAKE2s-256", null, 32, false),
        new(HashAlgorithmKind.Blake2b_256, "blake2b-256", "BLAKE2b-256", null, 32, false),
        new(HashAlgorithmKind.Blake2b_512, "blake2b-512", "BLAKE2b-512", null, 64, false),
        new(HashAlgorithmKind.Blake3, "blake3", "BLAKE3", null, 32, false),

        // Other
        new(HashAlgorithmKind.Sm3, "sm3", "SM3", null, 32, false),
        new(HashAlgorithmKind.Whirlpool, "whirlpool", "Whirlpool", null, 64, false),

        // Legacy, kept to check older published checksums
        new(HashAlgorithmKind.Sha1, "sha1", "SHA-1", HashAlgorithmName.SHA1, 20, true),
        new(HashAlgorithmKind.Ripemd160, "ripemd160", "RIPEMD-160", null, 20, false),
        new(HashAlgorithmKind.Md5, "md5", "MD5", HashAlgorithmName.MD5, 16, true),
        new(HashAlgorithmKind.Crc32, "crc32", "CRC32", null, 4, true),
    ];

    /// <summary>The algorithms the current platform can compute.</summary>
    public static IReadOnlyList<HashAlgorithmInfo> Supported { get; } = [.. All.Where(a => a.IsSupported)];

    /// <summary>Gets the description of <paramref name="kind"/>.</summary>
    public static HashAlgorithmInfo Get(HashAlgorithmKind kind) =>
        All.FirstOrDefault(a => a.Kind == kind)
        ?? throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown hash algorithm.");

    /// <summary>
    /// Parses an algorithm name, ignoring case and separators, so that
    /// <c>sha256</c>, <c>SHA-256</c> and <c>Sha_256</c> are all accepted.
    /// </summary>
    public static bool TryParse(string? name, [NotNullWhen(true)] out HashAlgorithmInfo? algorithm)
    {
        algorithm = null;
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        var key = Normalize(name);
        algorithm = Aliases.TryGetValue(key, out var kind) ? Get(kind) : All.FirstOrDefault(a => Normalize(a.Id) == key);
        return algorithm is not null;
    }

    /// <summary>
    /// Supported algorithms whose hexadecimal digest has <paramref name="hexLength"/> characters,
    /// most common first (for example SHA-256 before SHA3-256).
    /// </summary>
    public static IEnumerable<HashAlgorithmInfo> WithHexLength(int hexLength) =>
        Supported.Where(a => a.HexLength == hexLength);

    /// <summary>Whether any known algorithm produces a digest with <paramref name="hexLength"/> characters.</summary>
    public static bool IsKnownHexLength(int hexLength) => All.Any(a => a.HexLength == hexLength);

    private static string Normalize(string name) =>
        string.Concat(name.Where(char.IsLetterOrDigit)).ToUpperInvariant();
}
