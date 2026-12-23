using System.Buffers.Binary;
using System.IO.Hashing;
using System.Security.Cryptography;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Digests;

namespace HashVerifier.Core;

/// <summary>Incremental hash computation, whichever library provides the algorithm.</summary>
internal abstract class StreamingHash : IDisposable
{
    /// <summary>Creates the hash for <paramref name="info"/>: the .NET implementation if there is one, else a managed one.</summary>
    public static StreamingHash Create(HashAlgorithmInfo info) =>
        info.Name is { } name
            ? new PlatformHash(name)
            : info.Kind switch
            {
                HashAlgorithmKind.Crc32 => new Crc32Hash(),
                HashAlgorithmKind.Sha224 => new ManagedHash(new Sha224Digest()),
                HashAlgorithmKind.Sha512_224 => new ManagedHash(new Sha512tDigest(224)),
                HashAlgorithmKind.Sha512_256 => new ManagedHash(new Sha512tDigest(256)),
                HashAlgorithmKind.Sha3_224 => new ManagedHash(new Sha3Digest(224)),
                HashAlgorithmKind.Blake2s_256 => new ManagedHash(new Blake2sDigest(256)),
                HashAlgorithmKind.Blake2b_256 => new ManagedHash(new Blake2bDigest(256)),
                HashAlgorithmKind.Blake2b_512 => new ManagedHash(new Blake2bDigest(512)),
                HashAlgorithmKind.Blake3 => new ManagedHash(new Blake3Digest(256)),
                HashAlgorithmKind.Ripemd160 => new ManagedHash(new RipeMD160Digest()),
                HashAlgorithmKind.Whirlpool => new ManagedHash(new WhirlpoolDigest()),
                HashAlgorithmKind.Sm3 => new ManagedHash(new SM3Digest()),
                _ => throw new ArgumentOutOfRangeException(nameof(info), info.Kind, "Unknown hash algorithm."),
            };

    /// <summary>Adds the first <paramref name="count"/> bytes of <paramref name="buffer"/> to the hash.</summary>
    public abstract void Append(byte[] buffer, int count);

    /// <summary>Returns the digest of everything appended so far.</summary>
    public abstract byte[] Finish();

    public virtual void Dispose()
    {
    }

    private sealed class PlatformHash(HashAlgorithmName name) : StreamingHash
    {
        private readonly IncrementalHash _hash = IncrementalHash.CreateHash(name);

        public override void Append(byte[] buffer, int count) => _hash.AppendData(buffer, 0, count);

        public override byte[] Finish() => _hash.GetHashAndReset();

        public override void Dispose() => _hash.Dispose();
    }

    private sealed class ManagedHash(IDigest digest) : StreamingHash
    {
        public override void Append(byte[] buffer, int count) => digest.BlockUpdate(buffer, 0, count);

        public override byte[] Finish()
        {
            var result = new byte[digest.GetDigestSize()];
            digest.DoFinal(result, 0);
            return result;
        }
    }

    private sealed class Crc32Hash : StreamingHash
    {
        private readonly Crc32 _crc = new();

        public override void Append(byte[] buffer, int count) => _crc.Append(buffer.AsSpan(0, count));

        public override byte[] Finish()
        {
            // Checksums are published as a big-endian number; Crc32.GetCurrentHash() is little-endian.
            var result = new byte[sizeof(uint)];
            BinaryPrimitives.WriteUInt32BigEndian(result, _crc.GetCurrentHashAsUInt32());
            return result;
        }
    }
}
