namespace HashVerifier.Core;

/// <summary>License of HashVerifier and notices of the software it includes, embedded so that single-file builds carry them.</summary>
public static class LicenseTexts
{
    /// <summary>Returns the license followed by the third-party notices.</summary>
    public static string ReadAll() =>
        Read("LICENSE") + Environment.NewLine + Read("THIRD-PARTY-NOTICES.txt");

    private static string Read(string name)
    {
        using var stream = typeof(LicenseTexts).Assembly.GetManifestResourceStream(name)
            ?? throw new InvalidOperationException($"Missing embedded resource '{name}'.");
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd().ReplaceLineEndings();
    }
}
