using AutoMapper;
using Contacts.Auth.Application.AutoMapper;
using Contacts.Auth.Domain.Entities;
using FluentAssertions;

namespace Contacts.Auth.UnitTests.Application;

[TestClass]
public class AuthProfileTests
{
    [TestMethod]
    public void Map_User_ReturnsPublicIdentityFieldsOnly()
    {
        var uuid = Guid.Parse("6b6af63c-d829-4f39-a9fc-5a6cd4b7d351");
        var user = new User(
            42,
            uuid,
            "demo-user",
            "stored-password",
            "stored-salt",
            DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-01-01T00:00:00Z"));
        var configuration = new MapperConfiguration(configure =>
            configure.AddProfile<AuthProfile>());
        var mapper = configuration.CreateMapper();

        var result = mapper.Map<Contacts.Auth.Application.ViewModel.UserViewModel>(user);

        result.Should().BeEquivalentTo(new
        {
            UUId = uuid,
            Username = "demo-user"
        });
    }
}
