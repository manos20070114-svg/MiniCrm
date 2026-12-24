using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contacts.CreateContact;
using MiniCrm.Application.Contacts.DeleteContact;
using MiniCrm.Application.Contacts.GetContactById;
using MiniCrm.Application.Contacts.GetContacts;
using MiniCrm.Application.Contacts.UpdateContact;
using MiniCrm.Tests.Fakes;

namespace MiniCrm.Tests.Contacts
{
    public class ContactHandlerTests
    {
        private readonly FakeContactRepository _repository = new();
        private readonly CancellationToken _ct = CancellationToken.None;

        // ---------- Create ----------

        [Fact]
        public async Task Create_WithNewEmail_SavesContactAndReturnsItsId()
        {
            var handler = new CreateContactHandler(_repository);

            var id = await handler.HandleAsync(new CreateContactCommand("Maria", "Papadopoulou", "maria@test.gr", null), _ct);

            var saved = Assert.Single(_repository.Contacts);
            Assert.Equal(id, saved.Id);
        }

        [Fact]
        public async Task Create_WithEmailThatAlreadyExists_ThrowsConflict()
        {
            _repository.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var handler = new CreateContactHandler(_repository);

            await Assert.ThrowsAsync<ConflictException>(() =>
                handler.HandleAsync(new CreateContactCommand("Eleni", "Georgiou", "maria@test.gr", null), _ct));

            Assert.Single(_repository.Contacts); // nothing new was saved
        }

        [Fact]
        public async Task Create_WithSamePhoneAsAnotherContact_IsAllowed()
        {
            _repository.Seed("Maria", "Papadopoulou", "maria@test.gr", "6900000000");
            var handler = new CreateContactHandler(_repository);

            await handler.HandleAsync(new CreateContactCommand("Nikos", "Papadopoulos", "nikos@test.gr", "6900000000"), _ct);

            Assert.Equal(2, _repository.Contacts.Count);
        }

        // ---------- GetById ----------

        [Fact]
        public async Task GetById_WhenContactExists_ReturnsDto()
        {
            var maria = _repository.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var handler = new GetContactByIdHandler(_repository);

            var dto = await handler.HandleAsync(new GetContactByIdQuery(maria.Id), _ct);

            Assert.Equal(maria.Id, dto.Id);
            Assert.Equal("maria@test.gr", dto.Email);
        }

        [Fact]
        public async Task GetById_WhenContactDoesNotExist_ThrowsNotFound()
        {
            var handler = new GetContactByIdHandler(_repository);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.HandleAsync(new GetContactByIdQuery(Guid.NewGuid()), _ct));
        }

        // ---------- GetContacts (paging) ----------

        [Theory]
        [InlineData(0, 20, 1, 20)]     // page below 1 -> 1
        [InlineData(2, 500, 2, 100)]   // pageSize above 100 -> 100
        [InlineData(1, 0, 1, 10)]      // pageSize below 1 -> 10 (default)
        public async Task GetContacts_FixesBadPagingValuesQuietly(int page, int pageSize, int expectedPage, int expectedPageSize)
        {
            var handler = new GetContactsHandler(_repository);

            await handler.HandleAsync(new GetContactsQuery(page, pageSize, null), _ct);

            Assert.Equal(expectedPage, _repository.LastPage);
            Assert.Equal(expectedPageSize, _repository.LastPageSize);
        }

        [Fact]
        public async Task GetContacts_ReturnsTotalCountAndOnePageOfDtos()
        {
            _repository.Seed("Anna", "A", "a@test.gr");
            _repository.Seed("Bill", "B", "b@test.gr");
            _repository.Seed("Chris", "C", "c@test.gr");
            var handler = new GetContactsHandler(_repository);

            var result = await handler.HandleAsync(new GetContactsQuery(1, 2, null), _ct);

            Assert.Equal(3, result.TotalCount);
            Assert.Equal(2, result.Items.Count);
            Assert.Equal("Anna", result.Items[0].FirstName); // sorted by FirstName
        }

        // ---------- Update ----------

        [Fact]
        public async Task Update_WhenContactDoesNotExist_ThrowsNotFound()
        {
            var handler = new UpdateContactHandler(_repository);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.HandleAsync(new UpdateContactCommand(Guid.NewGuid(), "A", "B", "x@test.gr", null), _ct));
        }

        [Fact]
        public async Task Update_WithEmailOfAnotherContact_ThrowsConflict()
        {
            _repository.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var nikos = _repository.Seed("Nikos", "Papadopoulos", "nikos@test.gr");
            var handler = new UpdateContactHandler(_repository);

            await Assert.ThrowsAsync<ConflictException>(() =>
                handler.HandleAsync(new UpdateContactCommand(nikos.Id, "Nikos", "Papadopoulos", "maria@test.gr", null), _ct));
        }

        [Fact]
        public async Task Update_KeepingItsOwnEmail_IsAllowed()
        {
            var maria = _repository.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var handler = new UpdateContactHandler(_repository);

            await handler.HandleAsync(new UpdateContactCommand(maria.Id, "Maria", "Nikolaou", "maria@test.gr", "6900000000"), _ct);

            Assert.Equal("Nikolaou", maria.LastName);
            Assert.Equal("6900000000", maria.PhoneNumber);
        }

        // ---------- Delete ----------

        [Fact]
        public async Task Delete_WhenContactExists_RemovesIt()
        {
            var maria = _repository.Seed("Maria", "Papadopoulou", "maria@test.gr");
            var handler = new DeleteContactHandler(_repository);

            await handler.HandleAsync(new DeleteContactCommand(maria.Id), _ct);

            Assert.Empty(_repository.Contacts);
        }

        [Fact]
        public async Task Delete_WhenContactDoesNotExist_ThrowsNotFound()
        {
            var handler = new DeleteContactHandler(_repository);

            await Assert.ThrowsAsync<NotFoundException>(() =>
                handler.HandleAsync(new DeleteContactCommand(Guid.NewGuid()), _ct));
        }
    }
}
