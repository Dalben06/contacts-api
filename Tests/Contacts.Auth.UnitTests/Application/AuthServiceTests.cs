using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoMapper;
using Contacts.Auth.Application.AutoMapper;
using Contacts.Auth.Application.Services;
using Contacts.Auth.Application.ViewModel;
using Contacts.Auth.Domain.Entities;
using Contacts.Auth.Domain.IRepositories;
using Contacts.Core.Configuration;
using FluentAssertions;
using Microsoft.IdentityModel.Tokens;
using Moq;

namespace Contacts.Auth.UnitTests.Application;

[TestClass]
public class AuthServiceTests
{
    private const string JwtSecret = "unit-test-secret-that-is-long-enough-for-hmac-sha256-signing";

    [TestMethod]
    public async Task Login_WhenUserDoesNotExist_ReturnsNotFoundNotification()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("missing-user"))
            .ReturnsAsync((User)null!);
        var service = CreateService(repository.Object);

        var response = await service.Login(new AuthViewModel
        {
            Username = "missing-user",
            Password = "password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("User not found!").Should().BeTrue();
    }

    [TestMethod]
    public async Task Login_WhenPasswordIsWrong_ReturnsInvalidPasswordNotification()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("demo-user"))
            .ReturnsAsync(CreateLegacyUser("correct-password"));
        var service = CreateService(repository.Object);

        var response = await service.Login(new AuthViewModel
        {
            Username = "demo-user",
            Password = "wrong-password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("Password invalid!").Should().BeTrue();
    }

    [TestMethod]
    public async Task Login_WithValidLegacyPassword_ReturnsUserAndSignedJwtClaims()
    {
        var user = CreateLegacyUser("correct-password");
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync(user.Username))
            .ReturnsAsync(user);
        var service = CreateService(repository.Object);
        var beforeLogin = DateTimeOffset.Now.AddDays(1);

        var response = await service.Login(new AuthViewModel
        {
            Username = user.Username,
            Password = "correct-password"
        });

        var tokenHandler = new JwtSecurityTokenHandler();
        var principal = tokenHandler.ValidateToken(
            response.Model.JWTToken,
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(JwtSecret)),
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                RequireSignedTokens = true,
                RequireExpirationTime = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                ValidateIssuer = false,
                ValidateAudience = false
            },
            out var validatedToken);
        var jwt = validatedToken.Should().BeOfType<JwtSecurityToken>().Subject;
        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.Username.Should().Be(user.Username);
        response.Model.UUId.Should().Be(user.UUId);
        response.Model.ExpiredDate.Should().BeOnOrAfter(beforeLogin);
        response.Model.ExpiredDate.Should().BeOnOrBefore(DateTimeOffset.Now.AddDays(1));
        jwt.Header.Alg.Should().Be(SecurityAlgorithms.HmacSha256);
        jwt.ValidTo.Should().BeCloseTo(response.Model.ExpiredDate.UtcDateTime, TimeSpan.FromSeconds(1));
        principal.FindFirst(ClaimTypes.Name)?.Value.Should().Be(user.Username);
        principal.FindFirst(ClaimTypes.NameIdentifier)?.Value.Should().Be(user.UUId.ToString());
    }

    [TestMethod]
    public async Task Login_WhenStoredHashIsMalformed_ReturnsNotification()
    {
        var user = new User("demo-user", "not-base64", "not-base64");
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync(user.Username))
            .ReturnsAsync(user);
        var service = CreateService(repository.Object);

        var response = await service.Login(new AuthViewModel
        {
            Username = user.Username,
            Password = "password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Invalid.Should().BeTrue();
    }

    [TestMethod]
    public async Task Login_WhenStoredSaltIsMalformed_ReturnsStorageNotification()
    {
        var user = new User(
            "demo-user",
            Convert.ToBase64String(new byte[64]),
            "not-base64");
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync(user.Username))
            .ReturnsAsync(user);
        var service = CreateService(repository.Object);

        var response = await service.Login(new AuthViewModel
        {
            Username = user.Username,
            Password = "password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Notifications.Should().ContainSingle()
            .Which.Should().NotBe("Password invalid!");
    }

    [TestMethod]
    public async Task Login_WhenRepositoryThrows_ReturnsNotification()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("demo-user"))
            .ThrowsAsync(new InvalidOperationException("repository unavailable"));
        var service = CreateService(repository.Object);

        var response = await service.Login(new AuthViewModel
        {
            Username = "demo-user",
            Password = "password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("repository unavailable").Should().BeTrue();
    }

    [TestMethod]
    public async Task Register_WhenUsernameAlreadyExists_DoesNotCreateUser()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("existing-user"))
            .ReturnsAsync(CreateLegacyUser("password"));
        var service = CreateService(repository.Object);

        var response = await service.Register(new AuthViewModel
        {
            Username = "existing-user",
            Password = "password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("Username already used").Should().BeTrue();
        repository.Verify(item => item.CreateUser(It.IsAny<RegisterUser>()), Times.Never);
    }

    [TestMethod]
    public async Task Register_WithAvailableUsername_CreatesLegacyUserAndReturnsMappedUser()
    {
        RegisterUser? persistedUser = null;
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("new-user"))
            .ReturnsAsync((User)null!);
        repository.Setup(item => item.CreateUser(It.IsAny<RegisterUser>()))
            .Callback<RegisterUser>(user => persistedUser = user)
            .ReturnsAsync((RegisterUser user) => new User(
                42,
                user.UUId,
                user.Username,
                user.Password,
                user.PasswordSalt,
                user.CreateDate,
                user.UpdateDate));
        var service = CreateService(repository.Object);

        var response = await service.Register(new AuthViewModel
        {
            Username = "new-user",
            Password = "correct-password"
        });

        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.Username.Should().Be("new-user");
        response.Model.UUId.Should().NotBeEmpty();
        persistedUser.Should().NotBeNull();
        Convert.FromBase64String(persistedUser!.Password).Should().HaveCount(64);
        Convert.FromBase64String(persistedUser.PasswordSalt).Should().HaveCount(128);
    }

    [TestMethod]
    public async Task Register_WithBlankPassword_DoesNotCreateUser()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("new-user"))
            .ReturnsAsync((User)null!);
        var service = CreateService(repository.Object);

        var response = await service.Register(new AuthViewModel
        {
            Username = "new-user",
            Password = " "
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Invalid.Should().BeTrue();
        repository.Verify(item => item.CreateUser(It.IsAny<RegisterUser>()), Times.Never);
    }

    [TestMethod]
    public async Task Register_WhenCreateThrows_ReturnsNotification()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUsernameAsync("new-user"))
            .ReturnsAsync((User)null!);
        repository.Setup(item => item.CreateUser(It.IsAny<RegisterUser>()))
            .ThrowsAsync(new InvalidOperationException("create failed"));
        var service = CreateService(repository.Object);

        var response = await service.Register(new AuthViewModel
        {
            Username = "new-user",
            Password = "correct-password"
        });

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("create failed").Should().BeTrue();
    }

    [TestMethod]
    public async Task IsUserAutheticated_WithEmptyUuid_ReturnsFalseWithoutRepositoryLookup()
    {
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        var service = CreateService(repository.Object);

        var result = await service.IsUserAutheticated(Guid.Empty);

        result.Should().BeFalse();
        service.UserSession.Should().BeNull();
        repository.Verify(item => item.GetUserByUUId(It.IsAny<Guid>()), Times.Never);
    }

    [TestMethod]
    public async Task IsUserAutheticated_WhenUserDoesNotExist_ReturnsFalse()
    {
        var userId = Guid.NewGuid();
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUUId(userId))
            .ReturnsAsync((User)null!);
        var service = CreateService(repository.Object);

        var result = await service.IsUserAutheticated(userId);

        result.Should().BeFalse();
        service.UserSession.Should().BeNull();
    }

    [TestMethod]
    public async Task IsUserAutheticated_WhenUserExists_PopulatesSession()
    {
        var user = CreateLegacyUser("password");
        var repository = new Mock<IAuthRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetUserByUUId(user.UUId))
            .ReturnsAsync(user);
        var service = CreateService(repository.Object);

        var result = await service.IsUserAutheticated(user.UUId);

        result.Should().BeTrue();
        service.UserSession.Should().BeEquivalentTo(new
        {
            UserId = user.Id,
            UserUUId = user.UUId,
            user.Username
        });
    }

    private static AuthService CreateService(IAuthRepository repository)
    {
        var mapperConfiguration = new MapperConfiguration(configuration =>
            configuration.AddProfile<AuthProfile>());
        var settings = new Settings
        {
            Configuration = new Configuration { Secret = JwtSecret }
        };

        return new AuthService(repository, mapperConfiguration.CreateMapper(), settings);
    }

    private static User CreateLegacyUser(string password)
    {
        var salt = Enumerable.Range(0, 128).Select(index => (byte)index).ToArray();
        using var hmac = new HMACSHA512(salt);
        var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

        return new User(
            42,
            Guid.Parse("8f9cb2a5-a4b0-4a22-b94e-d4ea854ad9fa"),
            "demo-user",
            Convert.ToBase64String(hash),
            Convert.ToBase64String(salt),
            DateTimeOffset.Parse("2026-01-01T00:00:00Z"),
            DateTimeOffset.Parse("2026-01-01T00:00:00Z"));
    }
}
