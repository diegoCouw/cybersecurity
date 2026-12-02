using CyberAcademy.Application.Challenges;
using CyberAcademy.Infrastructure.Content;
using Xunit;

namespace CodeLabs.Tests;

/// <summary>Controleert dat de hashes in de Academy-catalogus bij de vlaggen van deze opdrachten horen.</summary>
public class CatalogueConsistencyTests
{
    [Theory, Trait("Category", "Basis")]
    [InlineData("m3-code-sqli", Flags.Sqli)]
    [InlineData("m3-code-password", Flags.Password)]
    [InlineData("m3-code-path", Flags.PathTraversal)]
    public void CatalogueHash_MatchesFlag(string stepId, string flag)
    {
        var catalog = ChallengeCatalog.LoadEmbedded(ContentLoader.LoadEmbedded());
        var challenge = catalog.Find(stepId);

        Assert.NotNull(challenge);
        Assert.Equal(ChallengeService.HashFlag(flag), challenge.FlagSha256);
    }
}
