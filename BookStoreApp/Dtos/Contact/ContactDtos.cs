using BookStoreApp.Dtos.Common;
using System.ComponentModel.DataAnnotations;

namespace BookStoreApp.Dtos.Contact;

public class ContactMessageInputDto
{
    [Required, MaxLength(100)] public string Name { get; set; } = default!;
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = default!;
    [Required, MinLength(10), MaxLength(2000)] public string Message { get; set; } = default!;
}

public class ContactQueryParams
{
    public bool? IsRead { get; set; }       // null = all, true = read, false = unread
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public record ContactMessageDto(
    int Id, string Name, string Email, string Message, DateTime CreatedAt, bool IsRead);

public record ContactMessagesPageDto(int UnreadCount, PagedResult<ContactMessageDto> Messages);