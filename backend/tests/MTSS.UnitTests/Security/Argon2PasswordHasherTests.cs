using FluentAssertions;
using MTSS.Infrastructure.Security;
using Xunit;

namespace MTSS.UnitTests.Security;

public sealed class Argon2PasswordHasherTests
{
    private readonly Argon2PasswordHasher _hasher = new();

    [Fact]
    public void HashAndVerify_ValidPassword_ReturnsTrueAndUsesUniqueSalts()
    {
        const string password = "MtssStrong!Password#2026";
        var h1 = _hasher.HashPassword(password);
        var h2 = _hasher.HashPassword(password);

        h1.Should().StartWith("$argon2id$v=19$");
        h1.Should().NotBe(h2);
        _hasher.VerifyPassword(password, h1).Should().BeTrue();
        _hasher.VerifyPassword("WrongPassword!123", h1).Should().BeFalse();
    }
}
