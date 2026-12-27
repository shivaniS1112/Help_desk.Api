using Help_desk.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Help_desk.Api.DTOs;
using Help_desk.Api.Entities;
using Help_desk.Api.Services;
using Help_desk.Api.Repositories;

namespace Help_desk.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    //commented because we are using repositories now
    //private readonly AppDbContext _db;
    private readonly CurrentUser _currentUser;

    private readonly ITicketRepository _tickets;

    // Dependency injection happens here
    public TicketsController(ITicketRepository tickets ,CurrentUser currentUser)
    {
        _tickets = tickets;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(TicketStatus status,string? search,int page =1,int pageSize=20)
    {
        page = Math.Clamp(page, 1, 10000);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, total) = await _tickets.SearchAsync(status, search, page, pageSize);

        return Ok(new {total,page,pageSize,items});
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketRequest request)
    {
        var ticket = new Ticket
        {
            TenantId = _currentUser.TenantId,
            CreatedById = _currentUser.UserId,
            Title = request.Title.Trim(),
            Description = request.description.Trim(),
            Priority = request.Priority,
            Status = TicketStatus.Open
        };

        _tickets.Add(ticket);
        await _tickets.SaveChangesAsync();

        return StatusCode(201, new { ticket.Id });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _tickets.GetByIdAsync(id);

        return ticket is null ? NotFound() : Ok(ticket);
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateStatusRequest request)
    {
        var ticket = await _tickets.GetByIdAsync(id);
        if (ticket is null) return NotFound();

        var newStatus = request.Status!.Value;

        // Open -> InProgress -> Resolved -> Closed
        var allowed = (ticket.Status, newStatus) is
            (TicketStatus.Open, TicketStatus.InProgress) or
            (TicketStatus.InProgress, TicketStatus.Resolved) or
            (TicketStatus.Resolved, TicketStatus.Closed);

        if (!allowed)
            return BadRequest(new { message = $"Cannot change {ticket.Status} to {newStatus}." });

        ticket.Status = newStatus;
        ticket.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _tickets.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Ticket was changed by someone else. Reload it." });
        }

        return NoContent();
    }
}