using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Guests;
using DotnetHotel.Domain.Modules.Rooms;
using DotnetHotel.Domain.Modules.Reservations;
using DotnetHotel.Domain.Modules.Housekeeping;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DotnetHotel.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeType> EmployeeTypes => Set<EmployeeType>();
    public DbSet<EmployeeTypeAssignment> EmployeeTypeAssignments => Set<EmployeeTypeAssignment>();
    public DbSet<RoomType> RoomTypes => Set<RoomType>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Floor> Floors => Set<Floor>();
    public DbSet<Reservation> Reservations => Set<Reservation>();
    public DbSet<ReservationRoom> ReservationRooms => Set<ReservationRoom>();
    public DbSet<HousekeepingTask> HousekeepingTasks => Set<HousekeepingTask>();
    public DbSet<WebPushSubscription> WebPushSubscriptions => Set<WebPushSubscription>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<RefreshToken>(entity =>
        {
            entity.ToTable("refresh_tokens", "identity");
            entity.HasKey(token => token.Id);
            entity.Property(token => token.UserId).HasMaxLength(450).IsRequired();
            entity.Property(token => token.TokenHash).HasMaxLength(128).IsRequired();
            entity.HasIndex(token => token.TokenHash).IsUnique();
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<Guest>(entity =>
        {
            entity.ToTable("guests", "guest");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(320).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(50);
            entity.Property(item => item.Nationality).HasMaxLength(100);
            entity.Property(item => item.Address).HasMaxLength(1000);
            entity.Property(item => item.IdentityDocumentType).HasMaxLength(100);
            entity.Property(item => item.IdentityDocumentNumber).HasMaxLength(200);
            entity.Property(item => item.Notes).HasMaxLength(4000);
            entity.HasIndex(item => item.Email);
            entity.HasData(
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000001"),
                    Name = "Olivia Bennett",
                    Email = "olivia.bennett@example.com",
                    Phone = (string?)"+1 202 555 0141",
                    Nationality = (string?)"American",
                    DateOfBirth = (DateOnly?)new DateOnly(1988, 4, 12),
                    Address = (string?)"1428 Willow Street, Seattle, WA 98101",
                    IdentityDocumentType = (string?)"Passport",
                    IdentityDocumentNumber = (string?)"US-P-1842057",
                    Notes = (string?)"Prefers a quiet room.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000002"),
                    Name = "Mateo Silva",
                    Email = "mateo.silva@example.com",
                    Phone = (string?)"+34 612 555 018",
                    Nationality = (string?)"Spanish",
                    DateOfBirth = (DateOnly?)new DateOnly(1979, 9, 3),
                    Address = (string?)"Calle de Alcalá 84, Madrid 28009",
                    IdentityDocumentType = (string?)"Passport",
                    IdentityDocumentNumber = (string?)"ES-P-7294310",
                    Notes = (string?)"Returning guest.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000003"),
                    Name = "Aisha Rahman",
                    Email = "aisha.rahman@example.com",
                    Phone = (string?)"+44 20 7946 0284",
                    Nationality = (string?)"British",
                    DateOfBirth = (DateOnly?)new DateOnly(1992, 1, 24),
                    Address = (string?)"18 Elm Grove, London SW19 4HE",
                    IdentityDocumentType = (string?)"Passport",
                    IdentityDocumentNumber = (string?)"GB-P-5082614",
                    Notes = (string?)"Late arrival expected.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000004"),
                    Name = "Lucas Martin",
                    Email = "lucas.martin@example.com",
                    Phone = (string?)"+33 6 12 34 56 78",
                    Nationality = (string?)"French",
                    DateOfBirth = (DateOnly?)new DateOnly(1985, 7, 16),
                    Address = (string?)"27 Rue des Lilas, Lyon 69003",
                    IdentityDocumentType = (string?)"National ID",
                    IdentityDocumentNumber = (string?)"FR-ID-3928175",
                    Notes = (string?)"Business stay.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000005"),
                    Name = "Emma Chen",
                    Email = "emma.chen@example.com",
                    Phone = (string?)"+1 415 555 0176",
                    Nationality = (string?)"Canadian",
                    DateOfBirth = (DateOnly?)new DateOnly(1995, 11, 8),
                    Address = (string?)"509 Cedar Avenue, Vancouver, BC V6B 2W2",
                    IdentityDocumentType = (string?)"Passport",
                    IdentityDocumentNumber = (string?)"CA-P-6419038",
                    Notes = (string?)"Vegetarian breakfast requested.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000006"),
                    Name = "Noah Williams",
                    Email = "noah.williams@example.com",
                    Phone = (string?)"+1 312 555 0129",
                    Nationality = (string?)"American",
                    DateOfBirth = (DateOnly?)new DateOnly(1972, 3, 29),
                    Address = (string?)"731 North Clark Street, Chicago, IL 60610",
                    IdentityDocumentType = (string?)"Driver License",
                    IdentityDocumentNumber = (string?)"IL-DL-8204176",
                    Notes = (string?)"Wheelchair accessible room requested.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000007"),
                    Name = "Sofia Petrova",
                    Email = "sofia.petrova@example.com",
                    Phone = (string?)"+359 2 555 0148",
                    Nationality = (string?)"Bulgarian",
                    DateOfBirth = (DateOnly?)new DateOnly(1990, 6, 21),
                    Address = (string?)"12 Vitosha Boulevard, Sofia 1000",
                    IdentityDocumentType = (string?)"Passport",
                    IdentityDocumentNumber = (string?)"BG-P-2746193",
                    Notes = (string?)"Travelling with one child.",
                    IsActive = true,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                },
                new
                {
                    Id = Guid.Parse("20000000-0000-0000-0000-000000000008"),
                    Name = "Daniel Okafor",
                    Email = "daniel.okafor@example.com",
                    Phone = (string?)"+234 1 555 0192",
                    Nationality = (string?)"Nigerian",
                    DateOfBirth = (DateOnly?)new DateOnly(1968, 12, 5),
                    Address = (string?)"4 Marina Road, Lagos 101241",
                    IdentityDocumentType = (string?)"Passport",
                    IdentityDocumentNumber = (string?)"NG-P-9136402",
                    Notes = (string?)"Corporate account guest.",
                    IsActive = false,
                    CreatedAtUtc = SeedTimestamp,
                    UpdatedAtUtc = SeedTimestamp
                });
        });

        builder.Entity<EmployeeType>(entity =>
        {
            entity.ToTable("employee_types", "employee");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(4000);
            entity.HasIndex(item => item.Name).IsUnique();
            entity.HasData(
                new { Id = Guid.Parse("10000000-0000-0000-0000-000000000001"), Name = "Reception", Description = (string?)"Front desk and guest services", IsActive = true, CreatedAtUtc = SeedTimestamp, UpdatedAtUtc = SeedTimestamp },
                new { Id = Guid.Parse("10000000-0000-0000-0000-000000000002"), Name = "Room Cleaner", Description = (string?)"Housekeeping and room preparation", IsActive = true, CreatedAtUtc = SeedTimestamp, UpdatedAtUtc = SeedTimestamp },
                new { Id = Guid.Parse("10000000-0000-0000-0000-000000000003"), Name = "Cook", Description = (string?)"Kitchen and food service", IsActive = true, CreatedAtUtc = SeedTimestamp, UpdatedAtUtc = SeedTimestamp });
        });

        builder.Entity<Employee>(entity =>
        {
            entity.ToTable("employees", "employee");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(320).IsRequired();
            entity.Property(item => item.Phone).HasMaxLength(50);
            entity.Property(item => item.Notes).HasMaxLength(4000);
            entity.Property(item => item.IdentityUserId).HasMaxLength(450);
            entity.HasIndex(item => item.Email);
            entity.HasOne<IdentityUser>()
                .WithMany()
                .HasForeignKey(item => item.IdentityUserId)
                .OnDelete(DeleteBehavior.SetNull);
            entity.HasMany(item => item.TypeAssignments)
                .WithOne()
                .HasForeignKey(item => item.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<EmployeeTypeAssignment>(entity =>
        {
            entity.ToTable("employee_type_assignments", "employee");
            entity.HasKey(item => new { item.EmployeeId, item.EmployeeTypeId });
            entity.HasOne<EmployeeType>()
                .WithMany()
                .HasForeignKey(item => item.EmployeeTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<RoomType>(entity =>
        {
            entity.ToTable("room_types", "room");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(4000);
            entity.Property(item => item.BedConfiguration).HasMaxLength(500);
            entity.Property(item => item.DailyRate).HasPrecision(18, 2).IsRequired();
            entity.HasIndex(item => item.Name).IsUnique();
        });

        builder.Entity<Room>(entity =>
        {
            entity.ToTable("rooms", "room");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.RoomNumber).HasMaxLength(50).IsRequired();
            entity.Property(item => item.HousekeepingStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.HasIndex(item => item.RoomNumber).IsUnique();
            entity.HasOne(item => item.RoomType)
                .WithMany()
                .HasForeignKey(item => item.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.Property(item => item.GridRow).IsRequired();
            entity.Property(item => item.GridColumn).IsRequired();
        });

        builder.Entity<Floor>(entity =>
        {
            entity.ToTable("floors", "room");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Name).HasMaxLength(200).IsRequired();
            entity.HasIndex(item => item.Number).IsUnique();
        });

        builder.Entity<Reservation>(entity =>
        {
            entity.ToTable("reservations", "reservation");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(item => item.PaymentStatus).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(item => item.NightlyRate).HasPrecision(18, 2);
            entity.Property(item => item.PaymentAmount).HasPrecision(18, 2);
            entity.Property(item => item.TotalAmount).HasPrecision(18, 2);
            entity.Property(item => item.Notes).HasMaxLength(4000);
            entity.HasOne(item => item.Guest).WithMany().HasForeignKey(item => item.GuestId).OnDelete(DeleteBehavior.Restrict);
            entity.HasMany(item => item.Rooms).WithOne().HasForeignKey(item => item.ReservationId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(item => new { item.CheckInDate, item.CheckOutDate, item.Status });
        });

        builder.Entity<ReservationRoom>(entity =>
        {
            entity.ToTable("reservation_rooms", "reservation");
            entity.HasKey(item => new { item.ReservationId, item.RoomId });
            entity.Property(item => item.DailyRate).HasPrecision(18, 2).IsRequired();
            entity.HasOne(item => item.Room).WithMany().HasForeignKey(item => item.RoomId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<HousekeepingTask>(entity =>
        {
            entity.ToTable("tasks", "housekeeping");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Type).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(4000).IsRequired();
            entity.Property(item => item.Status).HasConversion<string>().HasMaxLength(30).IsRequired();
            entity.Property(item => item.CreatedByUserId).HasMaxLength(450);
            entity.HasIndex(item => new { item.ReservationId, item.RoomId })
                .IsUnique()
                .HasFilter("\"ReservationId\" IS NOT NULL AND \"RoomId\" IS NOT NULL");
            entity.HasIndex(item => new { item.AssignedEmployeeId, item.Status, item.IsUrgent });
            entity.HasOne(item => item.Room).WithMany().HasForeignKey(item => item.RoomId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(item => item.AssignedEmployee).WithMany().HasForeignKey(item => item.AssignedEmployeeId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne<Reservation>().WithMany().HasForeignKey(item => item.ReservationId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<WebPushSubscription>(entity =>
        {
            entity.ToTable("web_push_subscriptions", "housekeeping");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.UserId).HasMaxLength(450).IsRequired();
            entity.Property(item => item.Endpoint).HasMaxLength(2048).IsRequired();
            entity.Property(item => item.P256dh).HasMaxLength(512).IsRequired();
            entity.Property(item => item.Auth).HasMaxLength(512).IsRequired();
            entity.HasIndex(item => item.Endpoint).IsUnique();
            entity.HasIndex(item => item.UserId);
            entity.HasOne<IdentityUser>().WithMany().HasForeignKey(item => item.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        builder.HasDefaultSchema("identity");
    }

    private static readonly DateTimeOffset SeedTimestamp = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
}
