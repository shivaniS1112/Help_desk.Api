using Help_desk.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Help_desk.Api.DTOs;
using Help_desk.Api.Entities;
using Help_desk.Api.Services;

namespace Help_desk.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/tickets")]
public class TicketsController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly CurrentUser _currentUser;

    // Dependency injection happens here
    public TicketsController(AppDbContext db,CurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var tickets = await _db.Tickets
            .AsNoTracking()
            .OrderByDescending(t => t.CreatedAt)
            .Take(20)
            .ToListAsync();

        return Ok(tickets);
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

        _db.Tickets.Add(ticket);
        await _db.SaveChangesAsync();

        return StatusCode(201, new { ticket.Id });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var ticket = await _db.Tickets.AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id);

        return ticket is null ? NotFound() : Ok(ticket);
    }

    [Authorize(Roles = "Admin,Agent")]
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, UpdateStatusRequest request)
    {
        var ticket = await _db.Tickets.FirstOrDefaultAsync(t => t.Id == id);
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
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Ticket was changed by someone else. Reload it." });
        }

        return NoContent();
    }
}