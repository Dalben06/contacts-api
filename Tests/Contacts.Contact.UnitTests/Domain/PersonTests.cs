using Contacts.Contact.Domain.Entities;
using Contacts.Contact.Domain.Enums;
using FluentAssertions;

namespace Contacts.Contact.UnitTests.Domain;

[TestClass]
public class PersonTests
{
    [TestMethod]
    public void Validate_WithValidContact_RemainsValidAndFormatsNumber()
    {
        var person = new Person(
            "Demo Contact",
            "11999991234",
            CountryCode.Brazil,
            null!,
            42);

        person.Validate();

        person.Valid.Should().BeTrue();
        person.FormatNumber.Should().Be("+5511999991234");
        person.CreateUserId.Should().Be(42);
        person.UpdateUserId.Should().Be(42);
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Validate_WithBlankName_AddsNotification(string name)
    {
        var person = CreatePerson(name: name);

        person.Validate();

        person.Invalid.Should().BeTrue();
        person.Notifications.Should().ContainSingle();
    }

    [TestMethod]
    public void Validate_WithNameLongerThanFiftyCharacters_AddsNotification()
    {
        var person = CreatePerson(name: new string('N', 51));

        person.Validate();

        person.Invalid.Should().BeTrue();
        person.Notifications.Should().ContainSingle();
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("phone without digits")]
    public void Validate_WithNumberWithoutDigits_AddsNotification(string number)
    {
        var person = CreatePerson(number: number);

        person.Validate();

        person.Invalid.Should().BeTrue();
        person.Notifications.Should().ContainSingle();
    }

    [TestMethod]
    public void Validate_WithNumberLongerThanTwentyCharacters_AddsNotification()
    {
        var person = CreatePerson(number: new string('1', 21));

        person.Validate();

        person.Invalid.Should().BeTrue();
        person.Notifications.Should().ContainSingle();
    }

    [TestMethod]
    public void Validate_WithEmailLongerThanTwoHundredFiftyCharacters_AddsNotification()
    {
        var person = CreatePerson(email: $"{new string('a', 242)}@demo.test");

        person.Validate();

        person.Invalid.Should().BeTrue();
        person.Notifications.Should().ContainSingle();
    }

    [TestMethod]
    public void Disable_WithUser_MarksContactDeletedAndUpdatesAudit()
    {
        var person = CreatePerson();
        var beforeDisable = DateTimeOffset.UtcNow;

        person.Disable(73);

        var afterDisable = DateTimeOffset.UtcNow;
        person.IsDeleted.Should().BeTrue();
        person.DeleteDate.Should().BeOnOrAfter(beforeDisable);
        person.DeleteDate.Should().BeOnOrBefore(afterDisable);
        person.UpdateDate.Should().Be(person.DeleteDate!.Value);
        person.DeleteUserId.Should().Be(73);
        person.UpdateUserId.Should().Be(73);
    }

    private static Person CreatePerson(
        string name = "Demo Contact",
        string number = "11999991234",
        string email = "contact@demo.test") =>
        new(name, number, CountryCode.Brazil, email, 42);
}
