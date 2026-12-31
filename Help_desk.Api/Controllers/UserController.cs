using Help_desk.Api.DTOs;
using Help_desk.Api.Entities;
using Help_desk.Api.Repositories;
using Help_desk.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace Help_desk.Api.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/users")]
public class UsersController(
    IUserRepository users,
    CurrentUser currentUser,
    IPasswordHasher<User> hasher) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var list = await users.GetByTenantAsync(currentUser.TenantId);

        // Never return PasswordHash
        return Ok(list.Select(u => new
        {
            u.Id,
            u.FullName,
            u.Email,
            Role = u.Role.ToString(),
            u.IsActive
        }));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateUserRequest request)
    {
        if (request.Role is not (Role.Agent or Role.Employee))
            return BadRequest(new { message = "Role must be Agent or Employee." });

        var email = request.Email.Trim().ToLowerInvariant();

        if (await users.EmailExistsAsync(email))
            return Conflict(new { message = "Email is already registered." });

        var user = new User
        {
            TenantId = currentUser.TenantId,
            FullName = request.FullName.Trim(),
            Email = email,
            Role = request.Role.Value
        };
        user.PasswordHash = hasher.HashPassword(user, request.Password);
        users.Add(user);

        try
        {
            await users.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Email is already registered." });
        }

        return StatusCode(201, new { user.Id });
    }
}
