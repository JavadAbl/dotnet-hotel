using System.Text;
using DotnetHotel.Application.Auth;
using DotnetHotel.Application.Common;
using DotnetHotel.Application.Modules.Employees;
using DotnetHotel.Application.Modules.Guests;
using DotnetHotel.Application.Modules.Rooms;
using DotnetHotel.Application.Modules.Reservations;
using DotnetHotel.Application.Modules.Reception;
using DotnetHotel.Application.Modules.Housekeeping;
using DotnetHotel.Application.Modules.Housekeeping.Services;
using DotnetHotel.Infrastructure.Auth;
using DotnetHotel.Infrastructure.Persistence;
using DotnetHotel.Infrastructure.Persistence.Repositories;
using DotnetHotel.Infrastructure.Security;
using DotnetHotel.Infrastructure.Notifications;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace DotnetHotel.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(options => options.Key.Length >= 32, "Jwt:Key must contain at least 32 characters.")
            .ValidateOnStart();
        services.AddOptions<WebPushOptions>()
            .Bind(configuration.GetSection(WebPushOptions.SectionName));

        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("Default")));

        services.AddIdentityCore<IdentityUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration is missing.");
        services.AddSingleton<JwtTokenService>();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
            });

        services.AddAuthorization();
        services.AddScoped<IdentitySeeder>();

        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        services.AddScoped<IGuestRepository, EfGuestRepository>();
        services.AddScoped<IEmployeeTypeRepository, EfEmployeeTypeRepository>();
        services.AddScoped<IEmployeeRepository, EfEmployeeRepository>();
        services.AddScoped<IRoomTypeRepository, EfRoomTypeRepository>();
        services.AddScoped<IRoomRepository, EfRoomRepository>();
        services.AddScoped<IFloorRepository, EfFloorRepository>();
        services.AddScoped<IReservationRepository, EfReservationRepository>();
        services.AddScoped<IHousekeepingRepository, EfHousekeepingRepository>();
        services.AddScoped<IRefreshTokenStore, EfRefreshTokenStore>();

        services.AddScoped<IUserAccountService, IdentityUserAccountService>();
        services.AddScoped<IAccessTokenService>(provider => provider.GetRequiredService<JwtTokenService>());
        services.AddScoped<IRefreshTokenService>(provider => provider.GetRequiredService<JwtTokenService>());

        services.AddScoped<IGuestService, DotnetHotel.Application.Modules.Guests.Services.GuestService>();
        services.AddScoped<IEmployeeTypeService, DotnetHotel.Application.Modules.Employees.Services.EmployeeTypeService>();
        services.AddScoped<IEmployeeService, DotnetHotel.Application.Modules.Employees.Services.EmployeeService>();
        services.AddScoped<IRoomTypeService, DotnetHotel.Application.Modules.Rooms.Services.RoomTypeService>();
        services.AddScoped<IRoomService, DotnetHotel.Application.Modules.Rooms.Services.RoomService>();
        services.AddScoped<IFloorService, DotnetHotel.Application.Modules.Rooms.Services.FloorService>();
        services.AddScoped<IReservationService, DotnetHotel.Application.Modules.Reservations.Services.ReservationService>();
        services.AddScoped<IHousekeepingService, HousekeepingService>();
        services.AddScoped<IHousekeepingPushSender, WebPushNotificationSender>();
        services.AddScoped<IReceptionService, DotnetHotel.Application.Modules.Reception.Services.ReceptionService>();
        services.AddScoped<IAuthService, DotnetHotel.Application.Auth.Services.AuthService>();
        return services;
    }
}
