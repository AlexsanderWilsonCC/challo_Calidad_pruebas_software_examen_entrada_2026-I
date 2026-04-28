using EventTicket.Application.Models;
using EventTicket.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventTicket.API.Controllers;

[ApiController]
[Route("events")]
public class EventsController(IEventService eventService) : ControllerBase
{
    [HttpGet]
    public Task<List<EventTicket.Domain.Entities.Event>> List([FromQuery] string? name, [FromQuery] DateTime? fromDate, [FromQuery] DateTime? toDate, [FromQuery] Guid? categoryId, [FromQuery] Guid? venueId)
        => eventService.GetAsync(new EventFilter(name, fromDate, toDate, categoryId, venueId));

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(Guid id) => (await eventService.GetByIdAsync(id)) is { } ev ? Ok(ev) : NotFound();

    [Authorize(Roles = "ADMIN,ORGANIZER")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EventRequest request) => Ok(await eventService.CreateAsync(request));

    [Authorize(Roles = "ADMIN,ORGANIZER")]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] EventRequest request) => (await eventService.UpdateAsync(id, request)) is { } ev ? Ok(ev) : NotFound();

    [Authorize(Roles = "ADMIN")]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id) => await eventService.DeleteAsync(id) ? NoContent() : NotFound();
}
