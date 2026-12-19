using Contacts.Auth.Domain.Entities;
using FluentAssertions;

namespace Contacts.Auth.UnitTests.Domain;

[TestClass]
public class RegisterUserTests
{
    [TestMethod]
    public void Constructor_WithValidCredentials_CreatesVerifiableLegacyHash()
    {
        var beforeCreation = DateTimeOffset.Now;

        var registeredUser = new RegisterUser("demo-user", "correct-password");

        var storedUser = new User(
            registeredUser.Id,
            registeredUser.UUId,
            registeredUser.Username,
            registeredUser.Password,
            registeredUser.PasswordSalt,
            registeredUser.CreateDate,
            registeredUser.UpdateDate);

        registeredUser.UUId.Should().NotBeEmpty();
        Convert.FromBase64String(registeredUser.Password).Should().HaveCount(64);
        Convert.FromBase64String(registeredUser.PasswordSalt).Should().HaveCount(128);
        registeredUser.CreateDate.Should().BeOnOrAfter(beforeCreation);
        registeredUser.UpdateDate.Should().Be(registeredUser.CreateDate);
        storedUser.IsCorrectPassword("correct-password").Should().BeTrue();
    }

    [TestMethod]
    public void Constructor_WithNullPassword_ThrowsArgumentNullException()
    {
        var act = () => new RegisterUser("demo-user", null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("password");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_WithBlankPassword_ThrowsArgumentException(string password)
    {
        var act = () => new RegisterUser("demo-user", password);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("password");
    }
}
