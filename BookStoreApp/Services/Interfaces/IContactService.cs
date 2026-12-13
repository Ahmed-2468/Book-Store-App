using BookStoreApp.Dtos.Contact;

namespace BookStoreApp.Services.Interfaces;

public interface IContactService
{
    Task SubmitAsync(ContactMessageInputDto dto);

    // Admin
    Task<ContactMessagesPageDto> GetAllAsync(ContactQueryParams p);
    Task<ContactMessageDto> MarkAsReadAsync(int id);
    Task DeleteAsync(int id);
}