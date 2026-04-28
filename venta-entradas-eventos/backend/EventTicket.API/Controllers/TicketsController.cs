using EventTicket.Application.Models;
using EventTicket.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace EventTicket.API.Controllers;

[ApiController]
[Route("tickets")]
public class TicketsController(ITicketService ticketService) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Buy([FromBody] TicketPurchaseRequest request) => Ok(await ticketService.PurchaseAsync(request));

    [Authorize]
    [HttpGet("user/{userId:guid}")]
    public Task<List<EventTicket.Domain.Entities.Ticket>> UserTickets(Guid userId) => ticketService.GetByUserAsync(userId);

    [Authorize]
    [HttpGet("{id:guid}/download")]
    public async Task<IActionResult> Download(Guid id)
    {
        var ticket = await ticketService.GetAsync(id);
        if (ticket is null) return NotFound();
        var content = Encoding.UTF8.GetBytes($"Ticket {ticket.Id} for event {ticket.EventId}
QR:{ticket.QrCode}");
        return File(content, "application/pdf", $"ticket-{ticket.Id}.pdf");
    }
}
