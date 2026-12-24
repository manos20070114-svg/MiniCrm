namespace MiniCrm.Application.Contacts.UpdateContact
{
    public record UpdateContactCommand(Guid Id, string FirstName, string LastName, string Email, string? PhoneNumber);
}
