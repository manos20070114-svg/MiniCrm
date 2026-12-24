using Microsoft.EntityFrameworkCore;
using MiniCrm.Application.Common;
using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Domain.Entities;
using MiniCrm.Infrastructure.Persistence;

namespace MiniCrm.Infrastructure.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly MiniCrmDbContext _miniCrmDbContext;

        public ContactRepository(MiniCrmDbContext miniCrmDbContext)
        {
            _miniCrmDbContext = miniCrmDbContext;
        }
        public async Task AddAsync(Contact contact, CancellationToken cancellationToken)
        {
            _miniCrmDbContext.Contacts.Add(contact);
            await _miniCrmDbContext.SaveChangesAsync(cancellationToken);

        }

        public async Task DeleteAsync(Guid id, CancellationToken cancellationToken)
        {
            var deleteContact = await GetByIdAsync(id, cancellationToken);
            if (deleteContact is null)
            {
                throw new NotFoundException($"You asked me to delete the contact with id {id} and it doesn't exist, that's a mistake!");
            }
            _miniCrmDbContext.Contacts.Remove(deleteContact);
            await _miniCrmDbContext.SaveChangesAsync(cancellationToken);

        }

        public async Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _miniCrmDbContext.Contacts.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<PagedResult<Contact>> SearchAsync(int page, int pageSize, string? searchText, CancellationToken cancellationToken)
        {
            IQueryable<Contact> query = _miniCrmDbContext.Contacts;

            if (!string.IsNullOrWhiteSpace(searchText)){
                query = query.Where(c => c.Email.Contains(searchText) || c.FirstName.Contains(searchText) || c.LastName.Contains(searchText));
            }

            int totalCount = await query.CountAsync(cancellationToken);
            var items = await query.OrderBy(c => c.FirstName).ThenBy(c => c.LastName).ThenBy(c => c.Email).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);

            return new PagedResult<Contact>(totalCount, items);
        }

        public async Task UpdateAsync(Contact contact, CancellationToken cancellationToken)
        {
            _miniCrmDbContext.Contacts.Update(contact);
            await _miniCrmDbContext.SaveChangesAsync(cancellationToken);
        }

        public async Task<bool> EmailExistsAsync(Guid? id, string email, CancellationToken cancellationToken)
        {
            bool result = await _miniCrmDbContext.Contacts.AnyAsync(c => c.Email == email && c.Id != id, cancellationToken);

            return result;
        }
    }
}
