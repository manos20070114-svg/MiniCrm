using MiniCrm.Application.Common.Exceptions;
using MiniCrm.Application.Contracts.Repositories;

namespace MiniCrm.Application.Contacts.UpdateContact
{
    public class UpdateContactHandler
    {
        private readonly IContactRepository _contactRepository;

        public UpdateContactHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task HandleAsync(UpdateContactCommand updateContactCommand, CancellationToken cancellationToken)
        {
            var result = await _contactRepository.GetByIdAsync(updateContactCommand.Id, cancellationToken);

            if (result is null)
            {
                throw new NotFoundException($"You asked me to find a contact with id {updateContactCommand.Id} and it doesn't exist, that's a mistake!");
            }

            bool emailTaken = await _contactRepository.EmailExistsAsync(updateContactCommand.Id, updateContactCommand.Email, cancellationToken);

            if (emailTaken)
            {
                throw new ConflictException($"There is another user with the email {updateContactCommand.Email}, please add another email");
            }

            result.Update(updateContactCommand.FirstName, updateContactCommand.LastName, updateContactCommand.Email, updateContactCommand.PhoneNumber);

            await _contactRepository.UpdateAsync(result, cancellationToken);
        }
    }
}
