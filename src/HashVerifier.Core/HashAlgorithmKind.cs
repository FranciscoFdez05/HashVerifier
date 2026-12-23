namespace HashVerifier.Core;

/// <summary>Hash algorithms supported by HashVerifier.</summary>
public enum HashAlgorithmKind
{
    /// <summary>MD5 (128-bit). Broken; use only to compare against published legacy checksums.</summary>
    Md5,

    /// <summary>SHA-1 (160-bit). Broken; use only to compare against published legacy checksums.</summary>
    Sha1,

    /// <summary>SHA-256 (SHA-2 family).</summary>
    Sha256,

    /// <summary>SHA-384 (SHA-2 family).</summary>
    Sha384,

    /// <summary>SHA-512 (SHA-2 family).</summary>
    Sha512,

    /// <summary>SHA3-256. Requires OS support.</summary>
    Sha3_256,

    /// <summary>SHA3-384. Requires OS support.</summary>
    Sha3_384,

    /// <summary>SHA3-512. Requires OS support.</summary>
    Sha3_512,

    /// <summary>CRC32 (IEEE 802.3, as used by ZIP). Detects accidental corruption only.</summary>
    Crc32,

    /// <summary>SHA-224 (SHA-2 family).</summary>
    Sha224,

    /// <summary>SHA-512/224 (SHA-2 family).</summary>
    Sha512_224,

    /// <summary>SHA-512/256 (SHA-2 family).</summary>
    Sha512_256,

    /// <summary>SHA3-224.</summary>
    Sha3_224,

    /// <summary>BLAKE2s with a 256-bit digest.</summary>
    Blake2s_256,

    /// <summary>BLAKE2b with a 256-bit digest.</summary>
    Blake2b_256,

    /// <summary>BLAKE2b with a 512-bit digest (the <c>b2sum</c> default).</summary>
    Blake2b_512,

    /// <summary>BLAKE3 with a 256-bit digest (the <c>b3sum</c> default).</summary>
    Blake3,

    /// <summary>RIPEMD-160.</summary>
    Ripemd160,

    /// <summary>Whirlpool (512-bit, ISO/IEC 10118-3).</summary>
    Whirlpool,

    /// <summary>SM3 (256-bit, Chinese national standard).</summary>
    Sm3,
}
