namespace MiniCrm.Application.Contacts
{
    public record ContactDto(Guid Id, string FirstName, string LastName, string Email, string? PhoneNumber);

}
