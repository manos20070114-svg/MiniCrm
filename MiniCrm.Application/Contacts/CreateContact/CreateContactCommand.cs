namespace MiniCrm.Application.Contacts.CreateContact
{
    public record CreateContactCommand(string FirstName, string LastName, string Email, string? PhoneNumber);
}
