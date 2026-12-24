using MiniCrm.Application.Common;
using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Domain.Entities;

namespace MiniCrm.Tests.Fakes
{
    // A "pretend database": a plain List in memory.
    // It keeps the same rules as the real ContactRepository, but needs no SQL Server.
    public class FakeContactRepository : IContactRepository
    {
        public List<Contact> Contacts { get; } = new();

        // Remembers what the handler asked for, so tests can check it.
        public int? LastPage { get; private set; }
        public int? LastPageSize { get; private set; }

        public Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
            => Task.FromResult(Contacts.FirstOrDefault(c => c.Id == id));

        public Task AddAsync(Contact contact, CancellationToken cancellationToken)
        {
            Contacts.Add(contact);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Contact contact, CancellationToken cancellationToken)
            => Task.CompletedTask; // the object in the list was already changed by contact.Update(...)

        public Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var contact = Contacts.FirstOrDefault(c => c.Id == id)
                ?? throw new NotFoundException($"Contact with id {id} was not found");
            Contacts.Remove(contact);
            return Task.CompletedTask;
        }

        public Task<PagedResult<Contact>> SearchAsync(int page, int pageSize, string? searchText, CancellationToken cancellationToken)
        {
            LastPage = page;
            LastPageSize = pageSize;

            var query = Contacts.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(searchText))
            {
                query = query.Where(c => c.FirstName.Contains(searchText) || c.LastName.Contains(searchText) || c.Email.Contains(searchText));
            }

            var filtered = query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName).ThenBy(c => c.Email).ToList();
            var items = filtered.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            return Task.FromResult(new PagedResult<Contact>(filtered.Count, items));
        }

        public Task<bool> EmailExistsAsync(Guid? id, string email, CancellationToken cancellationToken)
            => Task.FromResult(Contacts.Any(c => c.Email == email && c.Id != id));

        // Small helper for the "Arrange" part of tests.
        public Contact Seed(string first, string last, string email, string? phone = null)
        {
            var contact = new Contact(first, last, email, phone);
            Contacts.Add(contact);
            return contact;
        }
    }
}
