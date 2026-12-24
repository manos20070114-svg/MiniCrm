using MiniCrm.Application.Common;
using MiniCrm.Application.Contracts.Repositories;

namespace MiniCrm.Application.Contacts.GetContacts
{
    public class GetContactsHandler
    {
        private readonly IContactRepository _contactRepository;

        public GetContactsHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task<PagedResult<ContactDto>> HandleAsync(GetContactsQuery contactsQuery, CancellationToken cancellationToken)
        {

            var page = contactsQuery.Page < 1 ? 1 : contactsQuery.Page;
            var pageSize = contactsQuery.PageSize > 100 ? 100 : contactsQuery.PageSize < 1 ? 10 : contactsQuery.PageSize;

            
            var result = await _contactRepository.SearchAsync(page, pageSize, contactsQuery.SearchText, cancellationToken);

            var dtos = result.Items.Select(contactinfo => new ContactDto(contactinfo.Id, contactinfo.FirstName, contactinfo.LastName, contactinfo.Email, contactinfo.PhoneNumber)).ToList();
            int totalCount = result.TotalCount;


            return new PagedResult<ContactDto>(totalCount, dtos);
        }
    }
}
