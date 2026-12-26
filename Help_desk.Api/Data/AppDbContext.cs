using Help_desk.Api.Entities;
using Microsoft.EntityFrameworkCore;
using Help_desk.Api.Services;
namespace Help_desk.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options , CurrentUser currentUser) : DbContext(options)
{
    private int TenantId = currentUser.TenantId;
    private int UserId = currentUser.UserId;

    private bool IsEmployee => currentUser.IsEmployee;

    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<User> Users => Set<User>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> TicketComments => Set<TicketComment>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.HasIndex(x => x.Email).IsUnique();
            e.Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
            e.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId);
        });

        b.Entity<RefreshToken>()
            .HasOne<User>().WithMany().HasForeignKey(x => x.UserId);

        b.Entity<Ticket>(e =>
        {
            e.Property(x => x.Priority).HasConversion<string>().HasMaxLength(20);
            e.Property(x => x.Status).HasConversion<string>().HasMaxLength(20);
            e.HasIndex(x => new { x.TenantId, x.Status, x.CreatedAt });
            e.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.CreatedById);
        });

        b.Entity<TicketComment>(e =>
        {
            e.HasOne<Tenant>().WithMany().HasForeignKey(x => x.TenantId);
            e.HasOne<Ticket>().WithMany().HasForeignKey(x => x.TicketId);
            e.HasOne<User>().WithMany().HasForeignKey(x => x.UserId);
        });

        b.Entity<Ticket>().HasQueryFilter(t =>
            t.TenantId == TenantId && (!IsEmployee || t.CreatedById == UserId)
        );

        b.Entity<TicketComment>().HasQueryFilter(c => c.TenantId == TenantId
        );

        // Avoids SQL Server's "multiple cascade paths" error
        foreach (var fk in b.Model.GetEntityTypes().SelectMany(t => t.GetForeignKeys()))
            fk.DeleteBehavior = DeleteBehavior.Restrict;
    }
}