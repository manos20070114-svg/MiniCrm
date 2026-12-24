using System;
using MiniCrm.Domain.Entities;
using MiniCrm.Application.Common;

namespace MiniCrm.Application.Contracts.Repositories
{
    public interface IContactRepository
    {
        Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

        Task AddAsync(Contact contact, CancellationToken cancellationToken);

        Task UpdateAsync(Contact contact, CancellationToken cancellationToken);

        Task DeleteAsync(Guid id, CancellationToken cancellationToken);

        Task<PagedResult<Contact>> SearchAsync(int page, int pageSize, string? searchText, CancellationToken cancellationToken);

        Task<bool> EmailExistsAsync(Guid? id, string email, CancellationToken cancellationToken);
    }
}
