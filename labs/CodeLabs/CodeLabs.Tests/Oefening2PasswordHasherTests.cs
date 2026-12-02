using System.Security.Cryptography;
using System.Text;
using Xunit;
using Xunit.Abstractions;

namespace CodeLabs.Tests;

public sealed class Oefening2PasswordHasherTests(ITestOutputHelper output)
{
    [Fact, Trait("Category", "Basis")]
    public void CorrectPassword_Verifies()
    {
        var stored = PasswordHasher.Hash("Correct Horse Battery Staple");
        Assert.True(PasswordHasher.Verify("Correct Horse Battery Staple", stored));
    }

    [Fact, Trait("Category", "Basis")]
    public void WrongPassword_DoesNotVerify()
    {
        var stored = PasswordHasher.Hash("Correct Horse Battery Staple");
        Assert.False(PasswordHasher.Verify("correct horse battery staple", stored));
    }

    [Theory, Trait("Category", "Basis")]
    [InlineData("")]
    [InlineData("rommel")]
    [InlineData("v1.abc.def.ghi")]
    [InlineData("v1.600000.%%%.%%%")]
    public void BrokenStoredValue_ReturnsFalse_WithoutThrowing(string stored) =>
        Assert.False(PasswordHasher.Verify("wachtwoord", stored));

    [Fact, Trait("Category", "Security")]
    public void SamePassword_GivesDifferentHashes_BecauseOfRandomSalt() =>
        Assert.NotEqual(PasswordHasher.Hash("wachtwoord"), PasswordHasher.Hash("wachtwoord"));

    [Fact, Trait("Category", "Security")]
    public void StoredValue_IsNotAPlainFastHash()
    {
        var plain = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("wachtwoord")));
        Assert.NotEqual(plain.ToLowerInvariant(), PasswordHasher.Hash("wachtwoord").ToLowerInvariant());
    }

    [Fact, Trait("Category", "Security")]
    public void StoredValue_UsesTheRequestedFormatAndStrength()
    {
        var parts = PasswordHasher.Hash("wachtwoord").Split('.');

        Assert.Equal(4, parts.Length);
        Assert.Equal("v1", parts[0]);
        Assert.True(int.Parse(parts[1]) >= 600_000, "Gebruik minstens 600000 iteraties.");
        Assert.True(Convert.FromBase64String(parts[2]).Length >= 16, "Gebruik een salt van minstens 16 bytes.");
        Assert.Equal(32, Convert.FromBase64String(parts[3]).Length);
    }

    [Fact, Trait("Category", "Security")]
    public void Verify_UsesTheSaltAndIterationsFromTheStoredValue()
    {
        // Een waarde die met andere parameters is gemaakt moet nog steeds verifieerbaar zijn.
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2("oud-wachtwoord", salt, 650_000, HashAlgorithmName.SHA256, 32);
        var stored = $"v1.650000.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";

        Assert.True(PasswordHasher.Verify("oud-wachtwoord", stored));
        Assert.False(PasswordHasher.Verify("ander-wachtwoord", stored));
    }

    [Fact, Trait("Category", "Security")]
    public void Completion_WritesFlagWhenFixed()
    {
        var stored = PasswordHasher.Hash("wachtwoord");
        var parts = stored.Split('.');
        Assert.Equal(4, parts.Length);
        Assert.True(int.Parse(parts[1]) >= 600_000);
        Assert.NotEqual(stored, PasswordHasher.Hash("wachtwoord"));

        var file = LabSupport.Reward("oefening-2", Flags.Password);
        output.WriteLine($"Gefeliciteerd! Je vlag staat in {file}");
    }
}
