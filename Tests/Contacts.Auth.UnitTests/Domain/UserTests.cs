using System.Security.Cryptography;
using System.Text;
using Contacts.Auth.Domain.Entities;
using FluentAssertions;

namespace Contacts.Auth.UnitTests.Domain;

[TestClass]
public class UserTests
{
    private const string KnownPassword = "legacy-password";

    [TestMethod]
    public void IsCorrectPassword_WithKnownLegacyPassword_ReturnsTrue()
    {
        var user = CreateLegacyUser(KnownPassword);

        var result = user.IsCorrectPassword(KnownPassword);

        result.Should().BeTrue();
    }

    [TestMethod]
    public void IsCorrectPassword_WithWrongPassword_ReturnsFalse()
    {
        var user = CreateLegacyUser(KnownPassword);

        var result = user.IsCorrectPassword("wrong-password");

        result.Should().BeFalse();
    }

    [TestMethod]
    public void IsCorrectPassword_WithNullPassword_ThrowsArgumentNullException()
    {
        var user = CreateLegacyUser(KnownPassword);

        var act = () => user.IsCorrectPassword(null!);

        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("password");
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void IsCorrectPassword_WithBlankPassword_ThrowsArgumentException(string password)
    {
        var user = CreateLegacyUser(KnownPassword);

        var act = () => user.IsCorrectPassword(password);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("password");
    }

    [TestMethod]
    public void IsCorrectPassword_WithMalformedBase64Hash_ThrowsFormatException()
    {
        var user = new User("demo-user", "not-base64", Convert.ToBase64String(new byte[128]));

        var act = () => user.IsCorrectPassword(KnownPassword);

        act.Should().Throw<FormatException>();
    }

    [TestMethod]
    public void IsCorrectPassword_WithMalformedBase64Salt_ThrowsFormatException()
    {
        var user = new User(
            "demo-user",
            Convert.ToBase64String(new byte[64]),
            "not-base64");

        var act = () => user.IsCorrectPassword(KnownPassword);

        act.Should().Throw<FormatException>();
    }

    [TestMethod]
    public void IsCorrectPassword_WithInvalidHashLength_ThrowsArgumentException()
    {
        var user = new User(
            "demo-user",
            Convert.ToBase64String(new byte[63]),
            Convert.ToBase64String(new byte[128]));

        var act = () => user.IsCorrectPassword(KnownPassword);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("passwordHash");
    }

    [TestMethod]
    public void IsCorrectPassword_WithInvalidSaltLength_ThrowsArgumentException()
    {
        var user = new User(
            "demo-user",
            Convert.ToBase64String(new byte[64]),
            Convert.ToBase64String(new byte[127]));

        var act = () => user.IsCorrectPassword(KnownPassword);

        act.Should().Throw<ArgumentException>()
            .WithParameterName("passwordHash");
    }

    [TestMethod]
    public void Validate_WithEmptyUsername_AddsNotification()
    {
        var user = new User(string.Empty, "password", "salt");

        user.Validate();

        user.Invalid.Should().BeTrue();
        user.Notifications.Should().ContainSingle();
    }

    [TestMethod]
    public void Validate_WithUsername_RemainsValid()
    {
        var user = new User("demo-user", "password", "salt");

        user.Validate();

        user.Valid.Should().BeTrue();
    }

    private static User CreateLegacyUser(string password)
    {
        var salt = Enumerable.Range(0, 128).Select(index => (byte)index).ToArray();
        using var hmac = new HMACSHA512(salt);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        return new User(
            "demo-user",
            Convert.ToBase64String(hash),
            Convert.ToBase64String(salt));
    }
}
