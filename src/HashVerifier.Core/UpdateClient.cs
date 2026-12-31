namespace HashVerifier.Core;

/// <summary>Looks for new versions of HashVerifier on GitHub and downloads them.</summary>
public sealed class UpdateClient(HttpClient http)
{
    // Redirects to the file of the latest release. Unlike the GitHub API, it is not limited to
    // 60 requests per hour and IP address, which runs out quickly on shared addresses.
    private static readonly Uri LatestSumsUrl = new($"{ReleaseInfo.ReleasesUrl}/latest/download/SHA256SUMS");

    /// <summary>Returns the latest published release; drafts and pre-releases are not considered.</summary>
    /// <exception cref="HttpRequestException">GitHub cannot be reached or rejects the request.</exception>
    /// <exception cref="InvalidDataException">The response is not the expected one.</exception>
    public async Task<ReleaseInfo> GetLatestReleaseAsync(CancellationToken cancellationToken = default) =>
        ReleaseInfo.Parse(await http.GetStringAsync(LatestSumsUrl, cancellationToken).ConfigureAwait(false));

    /// <summary>
    /// Downloads a file and checks its SHA-256. The file is only kept if it is complete and matches.
    /// </summary>
    /// <returns><see langword="false"/> if the SHA-256 does not match.</returns>
    public async Task<bool> DownloadAsync(
        ReleaseAsset asset, string path, IProgress<double>? progress = null, CancellationToken cancellationToken = default)
    {
        var verified = false;
        try
        {
            using (var response = await http.GetAsync(
                asset.DownloadUrl, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false))
            {
                response.EnsureSuccessStatusCode();
                var total = response.Content.Headers.ContentLength;

                await using var source = await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
                await using var target = File.Create(path);
                var buffer = new byte[81920];
                long written = 0;
                int read;
                while ((read = await source.ReadAsync(buffer, cancellationToken).ConfigureAwait(false)) > 0)
                {
                    await target.WriteAsync(buffer.AsMemory(0, read), cancellationToken).ConfigureAwait(false);
                    written += read;
                    if (total > 0)
                    {
                        progress?.Report(Math.Min(1, (double)written / total.Value));
                    }
                }
            }

            (_, verified) = await FileHasher.VerifyAsync(
                path, HashAlgorithmKind.Sha256, asset.Sha256, cancellationToken: cancellationToken).ConfigureAwait(false);
            return verified;
        }
        finally
        {
            if (!verified)
            {
                File.Delete(path);
            }
        }
    }
}
