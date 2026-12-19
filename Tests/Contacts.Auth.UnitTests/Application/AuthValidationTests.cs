using System.ComponentModel.DataAnnotations;
using Contacts.Auth.Application.ViewModel;
using FluentAssertions;

namespace Contacts.Auth.UnitTests.Application;

[TestClass]
public class AuthValidationTests
{
    [TestMethod]
    public void Validate_WithMissingUsername_ReturnsUsernameValidationError()
    {
        var model = new AuthViewModel { Password = "valid-password" };

        var validationResults = Validate(model);

        validationResults.Should().ContainSingle()
            .Which.MemberNames.Should().ContainSingle("Username");
    }

    [TestMethod]
    public void Validate_WithMissingPassword_ReturnsPasswordValidationError()
    {
        var model = new AuthViewModel { Username = "demo-user" };

        var validationResults = Validate(model);

        validationResults.Should().ContainSingle()
            .Which.MemberNames.Should().ContainSingle("Password");
    }

    [TestMethod]
    public void Validate_WithCredentials_ReturnsNoErrors()
    {
        var model = new AuthViewModel
        {
            Username = "demo-user",
            Password = "valid-password"
        };

        var validationResults = Validate(model);

        validationResults.Should().BeEmpty();
    }

    private static IReadOnlyCollection<ValidationResult> Validate(AuthViewModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}
