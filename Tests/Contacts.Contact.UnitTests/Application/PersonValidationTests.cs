using System.ComponentModel.DataAnnotations;
using Contacts.Contact.Application.ViewModel;
using FluentAssertions;

namespace Contacts.Contact.UnitTests.Application;

[TestClass]
public class PersonValidationTests
{
    [TestMethod]
    public void Validate_WithMissingRequiredFields_ReturnsNameAndNumberErrors()
    {
        var model = new PersonViewModel();

        var validationResults = Validate(model);

        validationResults.SelectMany(result => result.MemberNames)
            .Should().BeEquivalentTo(["Name", "Number"]);
    }

    [TestMethod]
    public void Validate_WithInvalidEmail_ReturnsEmailError()
    {
        var model = CreateValidModel();
        model.Email = "not-an-email";

        var validationResults = Validate(model);

        validationResults.Should().ContainSingle()
            .Which.MemberNames.Should().ContainSingle("Email");
    }

    [TestMethod]
    public void Validate_WithFieldsOverMaximumLength_ReturnsErrorsForEachField()
    {
        var model = new PersonViewModel
        {
            Name = new string('N', 51),
            Number = new string('1', 21),
            Email = $"{new string('a', 242)}@demo.test"
        };

        var validationResults = Validate(model);

        validationResults.SelectMany(result => result.MemberNames)
            .Should().BeEquivalentTo(["Name", "Number", "Email"]);
    }

    [TestMethod]
    public void Validate_WithValidContact_ReturnsNoErrors()
    {
        var validationResults = Validate(CreateValidModel());

        validationResults.Should().BeEmpty();
    }

    private static PersonViewModel CreateValidModel() => new()
    {
        Name = "Demo Contact",
        Number = "11999991234",
        Email = "contact@demo.test",
        Code = 55,
        UserId = 42
    };

    private static IReadOnlyCollection<ValidationResult> Validate(PersonViewModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, true);
        return results;
    }
}
