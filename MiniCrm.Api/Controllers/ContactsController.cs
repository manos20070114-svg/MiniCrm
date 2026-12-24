using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Contacts.CreateContact;
using MiniCrm.Application.Contacts.DeleteContact;
using MiniCrm.Application.Contacts.GetContactById;
using MiniCrm.Application.Contacts.GetContacts;
using MiniCrm.Application.Contacts.UpdateContact;

namespace MiniCrm.Api.Controllers
{
    [ApiController]
    [Route("api/contacts")]
    public class ContactsController : ControllerBase
    {
        private readonly GetContactsHandler _getContactsHandler;
        private readonly CreateContactHandler _createContactHandler;
        private readonly DeleteContactHandler _deleteContactHandler;
        private readonly GetContactByIdHandler _getContactByIdHandler;
        private readonly UpdateContactHandler _updateContactHandler;

        public ContactsController(GetContactsHandler getContactsHandler, CreateContactHandler createContactHandler, DeleteContactHandler deleteContactHandler, 
            GetContactByIdHandler getContactByIdHandler, UpdateContactHandler updateContactHandler)
        {
            _getContactsHandler = getContactsHandler;
            _createContactHandler = createContactHandler;
            _deleteContactHandler = deleteContactHandler;
            _getContactByIdHandler = getContactByIdHandler;
            _updateContactHandler = updateContactHandler;
        }

        [HttpGet]
        public async Task<IActionResult> GetContacts(int page, int pageSize, string? searchText, CancellationToken cancellationToken)
        {
            var getContactsQuery = new GetContactsQuery(page, pageSize, searchText);

            var result = await _getContactsHandler.HandleAsync(getContactsQuery, cancellationToken);

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact(CreateContactCommand createContactCommand, CancellationToken cancellationToken)
        {
            var result = await _createContactHandler.HandleAsync(createContactCommand, cancellationToken);

            return CreatedAtAction(nameof(GetContactById), new { id = result }, result);
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteContact(Guid id, CancellationToken cancellationToken)
        {
            var deleteContactCommand = new DeleteContactCommand(id);

            await _deleteContactHandler.HandleAsync(deleteContactCommand, cancellationToken);

            return NoContent();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetContactById(Guid id, CancellationToken cancellationToken)
        {
            var getContactByIdQuery = new GetContactByIdQuery(id);

            var result = await _getContactByIdHandler.HandleAsync(getContactByIdQuery, cancellationToken);

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(Guid id, UpdateContactCommand updateContactCommand, CancellationToken cancellationToken)
        {

            if (id != updateContactCommand.Id)
                return BadRequest();

            await _updateContactHandler.HandleAsync(updateContactCommand, cancellationToken);
            

            return NoContent();
        }
    }
}
