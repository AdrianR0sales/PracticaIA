using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProgramaIA.Models;

namespace ProgramaIA.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : IdentityDbContext<Users>(options)
{
    public DbSet<TicketStatus> TicketStatus => Set<TicketStatus>();
    public DbSet<PriorityTicket> PriorityTicket => Set<PriorityTicket>();
    public DbSet<Ticket> Tickets => Set<Ticket>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.Entity<Users>().Property(x => x.FullName).HasMaxLength(200).IsRequired();
        builder.Entity<Users>().Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<Users>().Property(x => x.UpdatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<TicketStatus>().ToTable("TicketStatus").HasIndex(x => x.Name).IsUnique();
        builder.Entity<PriorityTicket>().HasIndex(x => x.Name).IsUnique();
        builder.Entity<Ticket>().ToTable("Tickets").HasIndex(x => x.TicketNumber).IsUnique();
        builder.Entity<Ticket>().Property(x => x.CreatedAT).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<TicketStatus>().Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<PriorityTicket>().Property(x => x.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        builder.Entity<Ticket>().HasOne(x => x.Status).WithMany(x => x.Tickets).HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.SetNull);
        builder.Entity<Ticket>().HasOne(x => x.Priority).WithMany(x => x.Tickets).HasForeignKey(x => x.PriorityId).OnDelete(DeleteBehavior.SetNull);
        ConfigureUserRelation(builder, nameof(Ticket.CreatedBy), nameof(Ticket.CreatedById));
        ConfigureUserRelation(builder, nameof(Ticket.AssignedTo), nameof(Ticket.AssignedToId));
        ConfigureUserRelation(builder, nameof(Ticket.ResolvedBy), nameof(Ticket.ResolvedById));
        ConfigureUserRelation(builder, nameof(Ticket.ClosedBy), nameof(Ticket.ClosedById));
    }

    private static void ConfigureUserRelation(ModelBuilder builder, string navigation, string foreignKey)
    {
        builder.Entity<Ticket>().HasOne<Users>(navigation).WithMany().HasForeignKey(foreignKey).OnDelete(DeleteBehavior.NoAction);
    }
}
