using AutoMapper;
using Contacts.Contact.Application.AutoMapper;
using Contacts.Contact.Application.ViewModel;
using Contacts.Contact.Domain.Entities;
using Contacts.Contact.Domain.Enums;
using FluentAssertions;

namespace Contacts.Contact.UnitTests.Application;

[TestClass]
public class ContactProfileTests
{
    [TestMethod]
    public void Map_WithFormattedNumberAndEmptyUuid_NormalizesAndCreatesOwnedContact()
    {
        var mapper = CreateMapper();
        var model = new PersonViewModel
        {
            Name = "Demo Contact",
            Number = "(11) 99999-1234",
            Email = "contact@demo.test",
            Code = 55,
            UserId = 42
        };

        var person = mapper.Map<Person>(model);

        person.Name.Should().Be("Demo Contact");
        person.Number.Should().Be("11999991234");
        person.Code.Should().Be(CountryCode.Brazil);
        person.Email.Should().Be("contact@demo.test");
        person.CreateUserId.Should().Be(42);
        person.UpdateUserId.Should().Be(42);
        person.UUId.Should().NotBeEmpty();
    }

    [TestMethod]
    public void Map_WithExistingUuid_PreservesUuid()
    {
        var mapper = CreateMapper();
        var uuid = Guid.Parse("025844a1-d1fe-4e42-bd41-460369b160d0");
        var model = new PersonViewModel
        {
            UUId = uuid,
            Name = "Demo Contact",
            Number = "11999991234",
            Email = "contact@demo.test",
            Code = 55,
            UserId = 42
        };

        var person = mapper.Map<Person>(model);

        person.UUId.Should().Be(uuid);
    }

    private static IMapper CreateMapper()
    {
        var configuration = new MapperConfiguration(configure =>
            configure.AddProfile<ContactProfile>());
        return configuration.CreateMapper();
    }
}
