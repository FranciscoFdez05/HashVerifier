using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace HashVerifier.Core;

/// <summary>A downloadable file of a release, with its published SHA-256.</summary>
public sealed record ReleaseAsset(string Name, Uri DownloadUrl, byte[] Sha256);

/// <summary>A published release of HashVerifier.</summary>
public sealed partial record ReleaseInfo(Version Version, IReadOnlyList<ReleaseAsset> Assets)
{
    internal const string ReleasesUrl = "https://github.com/FranciscoFdez05/HashVerifier/releases";

    /// <summary>Web page of the release, with its notes.</summary>
    public Uri PageUrl => new($"{ReleasesUrl}/tag/v{Version}");

    /// <summary>Reads the SHA256SUMS file of a release, whose file names carry the version (see scripts/build.ps1).</summary>
    /// <exception cref="InvalidDataException">The text does not list any file of HashVerifier.</exception>
    public static ReleaseInfo Parse(string sha256Sums)
    {
        Version? version = null;
        var assets = new List<ReleaseAsset>();
        foreach (var line in sha256Sums.Split('\n'))
        {
            if (!ChecksumEntry.TryParse(line, out var entry) || entry.Hash.Length != 32 || entry.FileName is null)
            {
                continue;
            }

            var match = AssetName().Match(entry.FileName);
            if (match.Success && Version.TryParse(match.Groups["version"].Value, out var assetVersion))
            {
                version ??= assetVersion;
                if (assetVersion == version)
                {
                    assets.Add(new ReleaseAsset(
                        entry.FileName, new Uri($"{ReleasesUrl}/download/v{version}/{entry.FileName}"), entry.Hash));
                }
            }
        }

        return version is null
            ? throw new InvalidDataException("Unexpected SHA256SUMS content.")
            : new ReleaseInfo(version, assets);
    }

    /// <summary>Whether this release is more recent than <paramref name="current"/>.</summary>
    public bool IsNewerThan(Version current) =>
        // Only X.Y.Z counts: System.Version considers 2.1.0 older than 2.1.0.0.
        Version > new Version(current.Major, current.Minor, Math.Max(current.Build, 0));

    /// <summary>Finds the installer or the portable executable for an architecture.</summary>
    public ReleaseAsset? FindAsset(Architecture architecture, bool installer)
    {
        var name = $"HashVerifier-{Version}-win-{architecture.ToString().ToLowerInvariant()}-{(installer ? "setup" : "portable")}.exe";
        return Assets.FirstOrDefault(a => a.Name == name);
    }

    [GeneratedRegex(@"^HashVerifier-(?<version>\d+\.\d+\.\d+)-win-[a-z0-9]+-(setup|portable)\.exe$")]
    private static partial Regex AssetName();
}
