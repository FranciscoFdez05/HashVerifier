using HashVerifier.Core;

namespace HashVerifier.Core.Tests;

public sealed class LicenseTextsTests
{
    [Fact]
    public void ReadAll_IncludesOwnLicenseAndThirdPartyNotices()
    {
        var text = LicenseTexts.ReadAll();

        Assert.StartsWith("MIT License", text);
        Assert.Contains("Legion of the Bouncy Castle", text);
        Assert.Contains("Notices of the .NET runtime", text);
    }
}
