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
}