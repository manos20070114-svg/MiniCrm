using MiniCrm.Application.Contracts.Repositories;

namespace MiniCrm.Application.Contacts.DeleteContact
{
    public class DeleteContactHandler
    {
        private readonly IContactRepository _contactRepository;

        public DeleteContactHandler(IContactRepository contactRepository)
        {
            _contactRepository = contactRepository;
        }

        public async Task HandleAsync(DeleteContactCommand deleteContactCommand, CancellationToken cancellationToken)
        {
            await _contactRepository.DeleteAsync(deleteContactCommand.Id, cancellationToken);
        }
    }
}
