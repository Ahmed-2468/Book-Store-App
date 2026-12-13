using BookStoreApp.Dtos.Common;
using BookStoreApp.Dtos.Contact;
using BookStoreApp.Exceptions;
using BookStoreApp.Models;
using BookStoreApp.Repository.Interfaces;
using BookStoreApp.Services.Interfaces;

namespace BookStoreApp.Services.Implementations;

public class ContactService : IContactService
{
    private readonly IUnitOfWork _uow;
    public ContactService(IUnitOfWork uow) => _uow = uow;

    public async Task SubmitAsync(ContactMessageInputDto dto)
    {
        var message = new ContactMessage
        {
            Name = dto.Name.Trim(),
            Email = dto.Email.Trim().ToLowerInvariant(),
            Message = dto.Message.Trim()
        };

        await _uow.ContactMessages.AddAsync(message);
        await _uow.SaveChangesAsync();
    }

    public async Task<ContactMessagesPageDto> GetAllAsync(ContactQueryParams p)
    {
        var page = Math.Max(1, p.Page);
        var size = Math.Clamp(p.PageSize, 1, 50);

        var (items, total) = await _uow.ContactMessages.GetPagedAsync(p.IsRead, page, size);
        var unread = await _uow.ContactMessages.CountUnreadAsync();

        var dtos = items.Select(ToDto).ToList();
        return new ContactMessagesPageDto(unread, new PagedResult<ContactMessageDto>(dtos, total, page, size));
    }

    public async Task<ContactMessageDto> MarkAsReadAsync(int id)
    {
        var message = await _uow.ContactMessages.GetByIdAsync(id)
                      ?? throw new NotFoundException("Message not found");

        if (!message.IsRead)
        {
            message.IsRead = true;
            await _uow.SaveChangesAsync();
        }

        return ToDto(message);
    }

    public async Task DeleteAsync(int id)
    {
        var message = await _uow.ContactMessages.GetByIdAsync(id)
                      ?? throw new NotFoundException("Message not found");

        _uow.ContactMessages.Delete(message);
        await _uow.SaveChangesAsync();
    }

    private static ContactMessageDto ToDto(ContactMessage m) =>
        new(m.Id, m.Name, m.Email, m.Message, m.CreatedAt, m.IsRead);
}