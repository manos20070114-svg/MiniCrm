using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;
using MiniCrm.Domain.Entities;

namespace MiniCrm.Application.Contacts.CreateContact
{
    public class CreateContactHandler
    {
        private readonly IContactRepository _contactRepository;

        public CreateContactHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task<Guid> HandleAsync(CreateContactCommand createContactCommand, CancellationToken cancellationToken)
        {
            var contact = new Contact(createContactCommand.FirstName, createContactCommand.LastName, createContactCommand.Email, createContactCommand.PhoneNumber);
            bool emailTaken = await _contactRepository.EmailExistsAsync(null, contact.Email, cancellationToken);

            if (emailTaken)
            {
                throw new ConflictException($"There is another user with the email {contact.Email}, please add another email");
            }

            await _contactRepository.AddAsync(contact, cancellationToken);
            return contact.Id;
        }
    }
}
