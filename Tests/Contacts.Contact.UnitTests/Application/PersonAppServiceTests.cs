using AutoMapper;
using Contacts.Contact.Application.AutoMapper;
using Contacts.Contact.Application.Services;
using Contacts.Contact.Application.ViewModel;
using Contacts.Contact.Domain.Entities;
using Contacts.Contact.Domain.Enums;
using Contacts.Contact.Domain.IRepositories;
using FluentAssertions;
using Moq;

namespace Contacts.Contact.UnitTests.Application;

[TestClass]
public class PersonAppServiceTests
{
    [TestMethod]
    public async Task GetContact_WhenOwnedContactExists_ReturnsMappedContact()
    {
        var uuid = Guid.Parse("f2d033b3-5c8b-4269-ad60-22348684e149");
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ReturnsAsync(CreatePerson(uuid: uuid));
        var service = CreateService(repository.Object);

        var response = await service.GetContact(uuid, 42);

        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.Should().BeEquivalentTo(new
        {
            UUId = uuid,
            Name = "Demo Contact",
            Number = "11999991234",
            Email = "contact@demo.test",
            Code = 55
        });
    }

    [TestMethod]
    public async Task GetContact_WhenRepositoryThrows_ReturnsNotification()
    {
        var uuid = Guid.NewGuid();
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ThrowsAsync(new InvalidOperationException("read failed"));
        var service = CreateService(repository.Object);

        var response = await service.GetContact(uuid, 42);

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("read failed").Should().BeTrue();
    }

    [TestMethod]
    public async Task GetContacts_WhenOwnedContactsExist_ReturnsMappedContacts()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetAllAsync(42))
            .ReturnsAsync(new[] { CreatePerson() });
        var service = CreateService(repository.Object);

        var response = await service.GetContacts(42);

        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.Should().ContainSingle()
            .Which.Name.Should().Be("Demo Contact");
    }

    [TestMethod]
    public async Task GetContacts_WhenRepositoryThrows_ReturnsNotification()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetAllAsync(42))
            .ThrowsAsync(new InvalidOperationException("list failed"));
        var service = CreateService(repository.Object);

        var response = await service.GetContacts(42);

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("list failed").Should().BeTrue();
    }

    [TestMethod]
    public async Task GetContactsFromFilter_WithBlankFilter_DoesNotQueryRepository()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        var service = CreateService(repository.Object);

        var response = await service.GetContactsFromFilter(" ", 42);

        response.Model.Should().BeNull();
        response.Notificacoes.Invalid.Should().BeTrue();
        repository.Verify(
            item => item.GetByFilterAsync(It.IsAny<string>(), It.IsAny<int>()),
            Times.Never);
    }

    [TestMethod]
    public async Task GetContactsFromFilter_WithFilter_ReturnsOwnedMatches()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetByFilterAsync("Demo", 42))
            .ReturnsAsync(new[] { CreatePerson() });
        var service = CreateService(repository.Object);

        var response = await service.GetContactsFromFilter("Demo", 42);

        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.Should().ContainSingle()
            .Which.Name.Should().Be("Demo Contact");
    }

    [TestMethod]
    public async Task GetContactsFromFilter_WhenRepositoryThrows_ReturnsNotification()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetByFilterAsync("Demo", 42))
            .ThrowsAsync(new InvalidOperationException("filter failed"));
        var service = CreateService(repository.Object);

        var response = await service.GetContactsFromFilter("Demo", 42);

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("filter failed").Should().BeTrue();
    }

    [TestMethod]
    public async Task CreateContact_WithValidModel_PersistsNormalizedOwnedContact()
    {
        Person? persistedPerson = null;
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.InsertAsync(It.IsAny<Person>()))
            .Callback<Person>(person => persistedPerson = person)
            .ReturnsAsync((Person person) => person);
        var service = CreateService(repository.Object);
        var model = CreateModel();
        model.Number = "(11) 99999-1234";

        var response = await service.CreateContact(model);

        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.UUId.Should().NotBeEmpty();
        response.Model.Number.Should().Be("11999991234");
        persistedPerson.Should().NotBeNull();
        persistedPerson!.CreateUserId.Should().Be(42);
        persistedPerson.UpdateUserId.Should().Be(42);
    }

    [TestMethod]
    public async Task CreateContact_WithInvalidModel_DoesNotPersistContact()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        var service = CreateService(repository.Object);
        var model = CreateModel();
        model.Name = " ";

        var response = await service.CreateContact(model);

        response.Model.Should().BeNull();
        response.Notificacoes.Invalid.Should().BeTrue();
        repository.Verify(item => item.InsertAsync(It.IsAny<Person>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateContact_WhenRepositoryThrows_ReturnsNotification()
    {
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.InsertAsync(It.IsAny<Person>()))
            .ThrowsAsync(new InvalidOperationException("insert failed"));
        var service = CreateService(repository.Object);

        var response = await service.CreateContact(CreateModel());

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("insert failed").Should().BeTrue();
    }

    [TestMethod]
    public async Task UpdateContact_WhenOwnedContactExists_PreservesInternalIdAndUpdatesContact()
    {
        var uuid = Guid.Parse("d99958ef-785a-4e9b-9ce1-35c20b9dac02");
        Person? updatedPerson = null;
        var original = CreatePerson(id: 73, uuid: uuid);
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42)).ReturnsAsync(original);
        repository.Setup(item => item.UpdateAsync(It.IsAny<Person>()))
            .Callback<Person>(person => updatedPerson = person)
            .ReturnsAsync(true);
        var service = CreateService(repository.Object);
        var model = CreateModel(uuid);
        model.Name = "Updated Contact";

        var response = await service.UpdateContact(model);

        response.Notificacoes.Valid.Should().BeTrue();
        response.Model.Name.Should().Be("Updated Contact");
        updatedPerson.Should().NotBeNull();
        updatedPerson!.Id.Should().Be(73);
        updatedPerson.UUId.Should().Be(uuid);
        updatedPerson.CreateUserId.Should().Be(42);
    }

    [TestMethod]
    public async Task UpdateContact_WithInvalidModel_DoesNotUpdateContact()
    {
        var uuid = Guid.NewGuid();
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ReturnsAsync(CreatePerson(uuid: uuid));
        var service = CreateService(repository.Object);
        var model = CreateModel(uuid);
        model.Name = string.Empty;

        var response = await service.UpdateContact(model);

        response.Model.Should().BeNull();
        response.Notificacoes.Invalid.Should().BeTrue();
        repository.Verify(item => item.UpdateAsync(It.IsAny<Person>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateContact_WhenContactIsMissingOrForeign_DoesNotUpdateContact()
    {
        var uuid = Guid.NewGuid();
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ReturnsAsync((Person)null!);
        var service = CreateService(repository.Object);

        var response = await service.UpdateContact(CreateModel(uuid));

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("Person not found!").Should().BeTrue();
        repository.Verify(item => item.UpdateAsync(It.IsAny<Person>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateContact_WhenRepositoryThrows_ReturnsNotification()
    {
        var uuid = Guid.NewGuid();
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ThrowsAsync(new InvalidOperationException("update lookup failed"));
        var service = CreateService(repository.Object);

        var response = await service.UpdateContact(CreateModel(uuid));

        response.Model.Should().BeNull();
        response.Notificacoes.Includes("update lookup failed").Should().BeTrue();
    }

    [TestMethod]
    public async Task RemoveContact_WhenOwnedContactExists_DisablesAndDeletesContact()
    {
        var uuid = Guid.NewGuid();
        Person? deletedPerson = null;
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ReturnsAsync(CreatePerson(uuid: uuid));
        repository.Setup(item => item.DeleteAsync(It.IsAny<Person>()))
            .Callback<Person>(person => deletedPerson = person)
            .ReturnsAsync(true);
        var service = CreateService(repository.Object);
        var beforeRemoval = DateTimeOffset.UtcNow;

        var response = await service.RemoveContact(uuid, 42);

        response.Notificacoes.Valid.Should().BeTrue();
        deletedPerson.Should().NotBeNull();
        deletedPerson!.IsDeleted.Should().BeTrue();
        deletedPerson.DeleteUserId.Should().Be(42);
        deletedPerson.UpdateUserId.Should().Be(42);
        deletedPerson.DeleteDate.Should().BeOnOrAfter(beforeRemoval);
        deletedPerson.DeleteDate.Should().BeOnOrBefore(DateTimeOffset.UtcNow);
    }

    [TestMethod]
    public async Task RemoveContact_WhenContactIsMissingOrForeign_DoesNotDeleteContact()
    {
        var uuid = Guid.NewGuid();
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ReturnsAsync((Person)null!);
        var service = CreateService(repository.Object);

        var response = await service.RemoveContact(uuid, 42);

        response.Notificacoes.Includes("Person not found!").Should().BeTrue();
        repository.Verify(item => item.DeleteAsync(It.IsAny<Person>()), Times.Never);
    }

    [TestMethod]
    public async Task RemoveContact_WhenRepositoryThrows_ReturnsNotification()
    {
        var uuid = Guid.NewGuid();
        var repository = new Mock<IPersonRepository>(MockBehavior.Strict);
        repository.Setup(item => item.GetById(uuid, 42))
            .ReturnsAsync(CreatePerson(uuid: uuid));
        repository.Setup(item => item.DeleteAsync(It.IsAny<Person>()))
            .ThrowsAsync(new InvalidOperationException("delete failed"));
        var service = CreateService(repository.Object);

        var response = await service.RemoveContact(uuid, 42);

        response.Notificacoes.Includes("delete failed").Should().BeTrue();
    }

    private static PersonAppService CreateService(IPersonRepository repository)
    {
        var configuration = new MapperConfiguration(configure =>
            configure.AddProfile<ContactProfile>());
        return new PersonAppService(repository, configuration.CreateMapper());
    }

    private static PersonViewModel CreateModel(Guid? uuid = null) => new()
    {
        UUId = uuid ?? Guid.NewGuid(),
        UserId = 42,
        Name = "Demo Contact",
        Number = "11999991234",
        Code = 55,
        Email = "contact@demo.test"
    };

    private static Person CreatePerson(int id = 73, Guid? uuid = null)
    {
        var person = new Person(
            "Demo Contact",
            "11999991234",
            CountryCode.Brazil,
            "contact@demo.test",
            42)
        {
            Id = id,
            UUId = uuid ?? Guid.NewGuid()
        };
        return person;
    }
}
