using DotnetHotel.Domain.Modules.Employees;
using DotnetHotel.Domain.Modules.Guests;
using DotnetHotel.Domain.Modules.Rooms;
using DotnetHotel.Domain.Modules.Reservations;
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

        builder.HasDefaultSchema("identity");
    }

    private static readonly DateTimeOffset SeedTimestamp = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
}
