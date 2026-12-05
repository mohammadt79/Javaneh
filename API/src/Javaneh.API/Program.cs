
using Javaneh.API.Configurations;
using Javaneh.API.Filters;
using Javaneh.API.Middleware;
using Javaneh.Application;
using Javaneh.Application.Interface.Services.Auth;
using Javaneh.Infrastructure.Identity;
using Javaneh.Infrastructure.Persistence;
using Javaneh.Infrastructure.Persistence.Logs;
using Javaneh.Infrastructure.Services.Auth;
using Javaneh.Infrastructure.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

// --------------------------------------------------
// 1. Builder
// --------------------------------------------------

var builder = WebApplication.CreateBuilder(args);

var configuration = builder.Configuration;

// --------------------------------------------------
// 2. Controllers
// --------------------------------------------------

builder.Services.AddControllers(options =>
{
    options.Filters.Add<GlobalResultHandling>();
});

// --------------------------------------------------
// 3. Configuration
// --------------------------------------------------

builder.Services.Configure<AppSettings>(
    configuration.GetSection("AppSettings"));

builder.Services.Configure<JwtSettings>(
    configuration.GetSection("Jwt"));

var appSettings = configuration
    .GetSection("AppSettings")
    .Get<AppSettings>()
    ?? throw new InvalidOperationException("AppSettings configuration is missing.");

var jwtSecretKey = configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("JWT SecretKey is missing.");

// --------------------------------------------------
// 4. Data Protection
// --------------------------------------------------

builder.Services.AddDataProtection();

// --------------------------------------------------
// 5. Database
// --------------------------------------------------

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddDbContext<LogsDbContext>(options =>
    options.UseSqlServer(
        configuration.GetConnectionString("LogsConnection")
    ));

// --------------------------------------------------
// 6. CORS
// --------------------------------------------------

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins(appSettings.Cors.AllowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// --------------------------------------------------
// 7. Identity
// --------------------------------------------------

builder.Services
    .AddIdentityCore<ApplicationUser>(options =>
    {
        options.User.RequireUniqueEmail = true;

        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
    })
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// --------------------------------------------------
// 8. Authentication & Authorization
// --------------------------------------------------

builder.Services.AddAuthenticationConfiguration(
    builder.Configuration);
builder.Services.AddAuthorization();

// --------------------------------------------------
// 9. Application Services
// --------------------------------------------------

builder.Services.AddApplication();

// --------------------------------------------------
// 10. Infrastructure Services
// --------------------------------------------------

builder.Services.AddInfrastructure();

builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

// --------------------------------------------------
// 11. Swagger
// --------------------------------------------------

builder.Services.AddSwaggerConfiguration();

// --------------------------------------------------
// 12. Build Application
// --------------------------------------------------

var app = builder.Build();

// --------------------------------------------------
// 13. Middleware Pipeline
// --------------------------------------------------

app.UseMiddleware<GlobalExceptionHandling>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication();

app.UseAuthorization();

// --------------------------------------------------
// 14. Endpoints
// --------------------------------------------------

app.MapControllers();

app.Run();
