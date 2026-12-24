using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;

namespace MiniCrm.Application.Contacts.GetContactById
{
    public class GetContactByIdHandler
    {
        private readonly IContactRepository _contactRepository;

        public GetContactByIdHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task<ContactDto> HandleAsync(GetContactByIdQuery contactByIdQuery, CancellationToken cancellationToken)
        {
            var result = await _contactRepository.GetByIdAsync(contactByIdQuery.Id, cancellationToken);

            if (result is null)
            {
                throw new NotFoundException($"You asked me to find a contact with id {contactByIdQuery.Id} and it doesn't exist, that's a mistake!");
            }

            return new ContactDto(result.Id, result.FirstName, result.LastName, result.Email, result.PhoneNumber);
        }
    }
}
