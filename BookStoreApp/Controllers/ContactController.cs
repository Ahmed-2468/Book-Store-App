using BookStoreApp.Dtos.Contact;
using BookStoreApp.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApp.Controllers;

[ApiController]
[Route("api/contact")]
public class ContactController : ControllerBase
{
    private readonly IContactService _contact;
    public ContactController(IContactService contact) => _contact = contact;

    // Public: the "Contact us" form
    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Submit(ContactMessageInputDto dto)
    {
        await _contact.SubmitAsync(dto);
        return Ok(new { message = "Thank you for contacting us. We will get back to you soon." });
    }

    // ---------- Admin ----------
    [Authorize(Roles = "Admin")]
    [HttpGet]
    public async Task<ActionResult<ContactMessagesPageDto>> GetAll([FromQuery] ContactQueryParams p)
        => Ok(await _contact.GetAllAsync(p));

    [Authorize(Roles = "Admin")]
    [HttpPatch("{id:int}/read")]
    public async Task<ActionResult<ContactMessageDto>> MarkAsRead(int id)
        => Ok(await _contact.MarkAsReadAsync(id));

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _contact.DeleteAsync(id);
        return NoContent();
    }
}