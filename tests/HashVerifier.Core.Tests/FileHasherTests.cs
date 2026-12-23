using System.Text;
using HashVerifier.Core;

namespace HashVerifier.Core.Tests;

public sealed class FileHasherTests : IDisposable
{
    private readonly string _tempFile = Path.GetTempFileName();

    public void Dispose() => File.Delete(_tempFile);

    // Standard test vectors for the message "abc".
    [Theory]
    [InlineData(HashAlgorithmKind.Md5, "900150983cd24fb0d6963f7d28e17f72")]
    [InlineData(HashAlgorithmKind.Sha1, "a9993e364706816aba3e25717850c26c9cd0d89d")]
    [InlineData(HashAlgorithmKind.Sha256, "ba7816bf8f01cfea414140de5dae2223b00361a396177a9cb410ff61f20015ad")]
    [InlineData(HashAlgorithmKind.Sha384, "cb00753f45a35e8bb5a03d699ac65007272c32ab0eded1631a8b605a43ff5bed8086072ba1e7cc2358baeca134c825a7")]
    [InlineData(HashAlgorithmKind.Sha512, "ddaf35a193617abacc417349ae20413112e6fa4e89a97ea20a9eeee64b55d39a2192992a274fc1a836ba3c23a3feebbd454d4423643ce80e2a9ac94fa54ca49f")]
    [InlineData(HashAlgorithmKind.Crc32, "352441c2")]
    [InlineData(HashAlgorithmKind.Sha224, "23097d223405d8228642a477bda255b32aadbce4bda0b3f7e36c9da7")]
    [InlineData(HashAlgorithmKind.Sha512_224, "4634270f707b6a54daae7530460842e20e37ed265ceee9a43e8924aa")]
    [InlineData(HashAlgorithmKind.Sha512_256, "53048e2681941ef99b2e29b76b4c7dabe4c2d0c634fc6d46e0e2f13107e7af23")]
    [InlineData(HashAlgorithmKind.Sha3_224, "e642824c3f8cf24ad09234ee7d3c766fc9a3a5168d0c94ad73b46fdf")]
    [InlineData(HashAlgorithmKind.Blake2s_256, "508c5e8c327c14e2e1a72ba34eeb452f37458b209ed63a294d999b4c86675982")]
    [InlineData(HashAlgorithmKind.Blake2b_256, "bddd813c634239723171ef3fee98579b94964e3bb1cb3e427262c8c068d52319")]
    [InlineData(HashAlgorithmKind.Blake2b_512, "ba80a53f981c4d0d6a2797b69f12f6e94c212f14685ac4b74b12bb6fdbffa2d17d87c5392aab792dc252d5de4533cc9518d38aa8dbf1925ab92386edd4009923")]
    [InlineData(HashAlgorithmKind.Blake3, "6437b3ac38465133ffb63b75273a8db548c558465d79db03fd359c6cd5bd9d85")]
    [InlineData(HashAlgorithmKind.Ripemd160, "8eb208f7e05d987a9b044a8e98c6b087f15a0bfc")]
    [InlineData(HashAlgorithmKind.Whirlpool, "4e2448a4c6f486bb16b6562c73b4020bf3043e3a731bce721ae1b303d97e6d4c7181eebdb6c57e277d0e34957114cbd6c797fc9d95d8b582d225292076d4eef5")]
    [InlineData(HashAlgorithmKind.Sm3, "66c7f0f462eeedd9d1f2d46bdc10e4e24167c4875cf2f7a2297da02b8f4ba8e0")]
    public async Task ComputeAsync_MatchesKnownVectors(HashAlgorithmKind algorithm, string expected)
    {
        await File.WriteAllTextAsync(_tempFile, "abc", Encoding.ASCII);

        var hash = await FileHasher.ComputeAsync(_tempFile, algorithm);

        Assert.Equal(expected, HashText.ToHex(hash));
    }

    [Fact]
    public async Task ComputeAsync_Sha3_MatchesKnownVector_WhenSupported()
    {
        if (!HashAlgorithms.Get(HashAlgorithmKind.Sha3_256).IsSupported)
        {
            return;
        }

        await File.WriteAllTextAsync(_tempFile, "abc", Encoding.ASCII);

        var hash = await FileHasher.ComputeAsync(_tempFile, HashAlgorithmKind.Sha3_256);

        Assert.Equal("3a985da74fe225b2045c172d6bd390bd855f086e3e9d525b46bfe24511431532", HashText.ToHex(hash));
    }

    [Fact]
    public async Task ComputeAsync_LargerThanBuffer_MatchesOneShotHash()
    {
        var data = new byte[FileHasher.BufferSize * 3 + 123];
        new Random(42).NextBytes(data);
        await File.WriteAllBytesAsync(_tempFile, data);

        var hash = await FileHasher.ComputeAsync(_tempFile, HashAlgorithmKind.Sha256);

        Assert.Equal(System.Security.Cryptography.SHA256.HashData(data), hash);
    }

    [Fact]
    public async Task ComputeAsync_EverySupportedAlgorithm_ProducesDeclaredSize()
    {
        await File.WriteAllTextAsync(_tempFile, "abc", Encoding.ASCII);

        foreach (var algorithm in HashAlgorithms.Supported)
        {
            var hash = await FileHasher.ComputeAsync(_tempFile, algorithm.Kind);
            Assert.Equal(algorithm.HashSizeBytes, hash.Length);
        }
    }

    [Fact]
    public async Task ComputeAsync_ReportsProgressUpToOne()
    {
        await File.WriteAllBytesAsync(_tempFile, new byte[FileHasher.BufferSize * 2]);
        var reports = new List<double>();

        await FileHasher.ComputeAsync(_tempFile, HashAlgorithmKind.Md5, new SyncProgress(reports.Add));

        Assert.Equal(0, reports[0]);
        Assert.Equal(1, reports[^1]);
        Assert.Equal(reports.Order(), reports);
    }

    [Fact]
    public async Task ComputeAsync_HonoursCancellation()
    {
        await File.WriteAllBytesAsync(_tempFile, new byte[1024]);
        using var cts = new CancellationTokenSource();
        await cts.CancelAsync();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => FileHasher.ComputeAsync(_tempFile, HashAlgorithmKind.Sha256, cancellationToken: cts.Token));
    }

    [Fact]
    public async Task VerifyAsync_DetectsMatchAndMismatch()
    {
        await File.WriteAllTextAsync(_tempFile, "abc", Encoding.ASCII);
        var good = Convert.FromHexString("900150983cd24fb0d6963f7d28e17f72");
        var bad = Convert.FromHexString("000150983cd24fb0d6963f7d28e17f72");

        Assert.True((await FileHasher.VerifyAsync(_tempFile, HashAlgorithmKind.Md5, good)).IsMatch);
        Assert.False((await FileHasher.VerifyAsync(_tempFile, HashAlgorithmKind.Md5, bad)).IsMatch);
    }

    /// <summary>Progress&lt;T&gt; posts asynchronously; this one reports inline so the test is deterministic.</summary>
    private sealed class SyncProgress(Action<double> report) : IProgress<double>
    {
        public void Report(double value) => report(value);
    }
}
