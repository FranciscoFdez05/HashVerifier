using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using HashVerifier.Core;

namespace HashVerifier.Core.Tests;

public sealed class UpdateTests : IDisposable
{
    private static readonly byte[] Payload = [1, 2, 3, 4, 5];
    private readonly string _path = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    public void Dispose() => File.Delete(_path);

    private static string Sums(string version) => $"""
        {new string('a', 64)}  hashverifier-cli-{version}-win-x64.exe
        {new string('b', 64)}  HashVerifier-{version}-win-x64-setup.exe
        {new string('c', 64)}  HashVerifier-{version}-win-arm64-portable.exe

        """;

    [Theory]
    [InlineData("2.1.0", false)]
    [InlineData("2.0.9", false)]
    [InlineData("2.1.1", true)]
    [InlineData("2.10.0", true)]
    public void IsNewerThan_ComparesWithAssemblyVersion(string version, bool expected) =>
        Assert.Equal(expected, ReleaseInfo.Parse(Sums(version)).IsNewerThan(new Version(2, 1, 0, 0)));

    [Fact]
    public void FindAsset_MatchesArchitectureAndKind()
    {
        var release = ReleaseInfo.Parse(Sums("2.2.0"));

        var setup = release.FindAsset(Architecture.X64, installer: true);
        Assert.Equal(
            "https://github.com/FranciscoFdez05/HashVerifier/releases/download/v2.2.0/HashVerifier-2.2.0-win-x64-setup.exe",
            setup?.DownloadUrl.ToString());
        Assert.Equal(new string('b', 64), HashText.ToHex(setup!.Sha256));
        Assert.Equal("HashVerifier-2.2.0-win-arm64-portable.exe", release.FindAsset(Architecture.Arm64, installer: false)?.Name);
        Assert.Null(release.FindAsset(Architecture.X86, installer: true));
    }

    [Theory]
    [InlineData("")]
    [InlineData("<html>Not found</html>")]
    [InlineData("d41d8cd98f00b204e9800998ecf8427e  HashVerifier-2.2.0-win-x64-setup.exe")]
    [InlineData("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa  ../HashVerifier-2.2.0-win-x64-setup.exe")]
    public void Parse_RejectsUnexpectedContent(string text) =>
        Assert.Throws<InvalidDataException>(() => ReleaseInfo.Parse(text));

    [Fact]
    public async Task GetLatestRelease_ReadsChecksumsOfLatestRelease()
    {
        using var http = new HttpClient(new StubHandler(request =>
        {
            Assert.EndsWith("/releases/latest/download/SHA256SUMS", request.RequestUri!.AbsoluteUri);
            return new HttpResponseMessage { Content = new StringContent(Sums("2.2.0")) };
        }));

        Assert.Equal(new Version(2, 2, 0), (await new UpdateClient(http).GetLatestReleaseAsync()).Version);
    }

    [Fact]
    public async Task Download_KeepsFileWhenHashMatches()
    {
        Assert.True(await DownloadAsync(HttpStatusCode.OK, Payload));
        Assert.Equal(Payload, await File.ReadAllBytesAsync(_path));
    }

    [Fact]
    public async Task Download_DeletesFileWhenHashDiffers()
    {
        Assert.False(await DownloadAsync(HttpStatusCode.OK, [9, 9, 9]));
        Assert.False(File.Exists(_path));
    }

    [Fact]
    public async Task Download_FailsOnHttpError()
    {
        await Assert.ThrowsAsync<HttpRequestException>(() => DownloadAsync(HttpStatusCode.NotFound, []));
        Assert.False(File.Exists(_path));
    }

    private async Task<bool> DownloadAsync(HttpStatusCode status, byte[] content)
    {
        using var http = new HttpClient(new StubHandler(_ => new HttpResponseMessage(status) { Content = new ByteArrayContent(content) }));
        var asset = new ReleaseAsset("file.exe", new Uri("https://example.com/file.exe"), SHA256.HashData(Payload));
        return await new UpdateClient(http).DownloadAsync(asset, _path);
    }

    private sealed class StubHandler(Func<HttpRequestMessage, HttpResponseMessage> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(respond(request));
    }
}
