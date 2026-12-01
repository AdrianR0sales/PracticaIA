using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProgramaIA.Data;
using ProgramaIA.Models;

namespace ProgramaIA.Services;

public class SeedService(IServiceProvider services, IConfiguration configuration)
{
    public async Task SeedAsync()
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();
        await EnsureTicketTablesAsync(db);

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Admin", "User" })
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = configuration["SeedAdmin:Email"];
        var password = configuration["SeedAdmin:Password"];
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<Users>>();
        if (!string.IsNullOrWhiteSpace(email) && !string.IsNullOrWhiteSpace(password) && !password.StartsWith("SET_VIA_", StringComparison.OrdinalIgnoreCase))
        {
            var admin = await userManager.FindByEmailAsync(email);
            if (admin is null)
            {
                admin = new Users
                {
                    UserName = email,
                    Email = email,
                    FullName = configuration["SeedAdmin:FullName"] ?? "Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, password);
                if (!result.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
            }

            if (!await userManager.IsInRoleAsync(admin, "Admin"))
                await userManager.AddToRoleAsync(admin, "Admin");
        }

        if (!await db.TicketStatus.AnyAsync())
        {
            await db.TicketStatus.AddRangeAsync(
                new TicketStatus { Name = "Open" },
                new TicketStatus { Name = "In Progress" },
                new TicketStatus { Name = "Closed" });
        }
        if (!await db.PriorityTicket.AnyAsync())
        {
            await db.PriorityTicket.AddRangeAsync(
                new PriorityTicket { Name = "Low" },
                new PriorityTicket { Name = "Normal" },
                new PriorityTicket { Name = "High" });
        }
        await db.SaveChangesAsync();
    }

    private static async Task EnsureTicketTablesAsync(AppDbContext db)
    {
        // EnsureCreated does not update an existing database. This keeps databases
        // created by an earlier model version compatible until migrations are applied.
        await db.Database.ExecuteSqlRawAsync("""
            IF OBJECT_ID(N'[dbo].[TicketStatus]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[TicketStatus]
                (
                    [Id] nvarchar(450) NOT NULL,
                    [Name] nvarchar(100) NOT NULL,
                    [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_TicketStatus_CreatedAt] DEFAULT (GETUTCDATE()),
                    [UpdatedAt] datetime2 NOT NULL,
                    CONSTRAINT [PK_TicketStatus] PRIMARY KEY ([Id])
                );
                CREATE UNIQUE INDEX [IX_TicketStatus_Name] ON [dbo].[TicketStatus] ([Name]);
            END;

            IF OBJECT_ID(N'[dbo].[PriorityTicket]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[PriorityTicket]
                (
                    [Id] int NOT NULL IDENTITY,
                    [Name] nvarchar(100) NOT NULL,
                    [CreatedAt] datetime2 NOT NULL CONSTRAINT [DF_PriorityTicket_CreatedAt] DEFAULT (GETUTCDATE()),
                    [UpdatedAt] datetime2 NOT NULL,
                    CONSTRAINT [PK_PriorityTicket] PRIMARY KEY ([Id])
                );
                CREATE UNIQUE INDEX [IX_PriorityTicket_Name] ON [dbo].[PriorityTicket] ([Name]);
            END;

            IF OBJECT_ID(N'[dbo].[Tickets]', N'U') IS NULL
            BEGIN
                CREATE TABLE [dbo].[Tickets]
                (
                    [Id] int NOT NULL IDENTITY,
                    [TicketNumber] nvarchar(20) NOT NULL,
                    [Title] nvarchar(255) NOT NULL,
                    [Description] nvarchar(max) NOT NULL,
                    [StatusId] nvarchar(450) NULL,
                    [PriorityId] int NULL,
                    [CreatedAT] datetime2 NOT NULL CONSTRAINT [DF_Tickets_CreatedAT] DEFAULT (GETUTCDATE()),
                    [UpdateAT] datetime2 NULL,
                    [ResolvedAT] datetime2 NULL,
                    [CloseAT] datetime2 NULL,
                    [DueDate] datetime2 NULL,
                    [CreatedById] nvarchar(450) NULL,
                    [AssignedToId] nvarchar(450) NULL,
                    [ResolvedById] nvarchar(450) NULL,
                    [ClosedById] nvarchar(450) NULL,
                    CONSTRAINT [PK_Tickets] PRIMARY KEY ([Id])
                );
                CREATE UNIQUE INDEX [IX_Tickets_TicketNumber] ON [dbo].[Tickets] ([TicketNumber]);
                CREATE INDEX [IX_Tickets_StatusId] ON [dbo].[Tickets] ([StatusId]);
                CREATE INDEX [IX_Tickets_PriorityId] ON [dbo].[Tickets] ([PriorityId]);
            END;
            """);
    }
}
