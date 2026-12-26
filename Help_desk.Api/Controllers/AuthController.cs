using Help_desk.Api.Data;
using Help_desk.Api.DTOs;
using Help_desk.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Help_desk.Api.Services;

namespace Help_desk.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    private readonly TokenService _tokens;

    public AuthController(AppDbContext db, IPasswordHasher<User> hasher , TokenService tokens)
    {
        _db = db;
        _hasher = hasher;
        _tokens = tokens;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        if (await _db.Users.AnyAsync(u => u.Email == email))
            return Conflict(new { message = "Email is already registered." });

        // Save both or neither
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var tenant = new Tenant { Name = request.CompanyName.Trim() };
        _db.Tenants.Add(tenant);
        await _db.SaveChangesAsync();   // generates tenant.Id

        var user = new User
        {
            TenantId = tenant.Id,
            FullName = request.FullName.Trim(),
            Email = email,
            Role = Role.Admin
        };
        user.PasswordHash = _hasher.HashPassword(user, request.Password);
        _db.Users.Add(user);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            // Same email registered at the same moment
            return Conflict(new { message = "Email is already registered." });
        }

        await transaction.CommitAsync();

        return StatusCode(201, new { tenantId = tenant.Id, userId = user.Id });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var user = await _db.Users.SingleOrDefaultAsync(u => u.Email == email && u.IsActive);

        if (user is null ||
            _hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password)
                == PasswordVerificationResult.Failed)
            return Unauthorized(new { message = "Invalid email or password." });

        return Ok(new { accessToken = _tokens.Create(user) });
    }
}