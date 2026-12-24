
namespace MiniCrm.Application.Contacts.GetContacts
{
    public record GetContactsQuery(int Page, int PageSize, string? SearchText);
}
