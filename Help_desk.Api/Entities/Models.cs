using System.ComponentModel.DataAnnotations;

namespace Help_desk.Api.Entities;

public enum Role { Admin, Agent, Employee }
public enum Priority { Low, Medium, High }
public enum TicketStatus { Open, InProgress, Resolved, Closed }

public class Tenant
{
    public int Id { get; set; }
    [MaxLength(150)] public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class User
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    [MaxLength(100)] public string FullName { get; set; } = "";
    [MaxLength(256)] public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public Role Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RefreshToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    [MaxLength(200)] public string TokenHash { get; set; } = "";
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }
}

public class Ticket
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    [MaxLength(200)] public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public int CreatedById { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = [];
}

public class TicketComment
{
    public int Id { get; set; }
    public int TenantId { get; set; }
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string Body { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
