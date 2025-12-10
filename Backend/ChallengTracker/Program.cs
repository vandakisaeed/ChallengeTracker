using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using ChallengTracker.Infrastructure.Checks;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using System.Text.Json;
using Prometheus;
using ChallengTracker.Infrastructure;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Mvc;
using ChallengTracker.Application.Interfaces;
using ChallengTracker.Application.Services;
using ChallengTracker.Infrastructure.Auth;
using ChallengTracker.Api.Endpoints;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

// Configure Serilog early
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/challengetracker-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseSerilog();

// Configure Jwt Settings
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection("Jwt"));
var jwtSettings = builder.Configuration.GetSection("Jwt").Get<JwtSettings>() ?? new JwtSettings();

// Register DbContext (SQLite)
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=challenge.db"));

// Auth
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidateAudience = true,
        ValidAudience = jwtSettings.Audience,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret)),
        ValidateLifetime = true
    };
    // Add simple event logging for diagnostics
    options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents
    {
        OnMessageReceived = ctx =>
        {
            try { Console.WriteLine($"[Jwt] OnMessageReceived Authorization: {ctx.Request.Headers["Authorization"]}"); } catch { }
            return Task.CompletedTask;
        },
        OnAuthenticationFailed = ctx =>
        {
            try { Console.WriteLine($"[Jwt] OnAuthenticationFailed: {ctx.Exception?.Message}"); } catch { }
            return Task.CompletedTask;
        },
        OnTokenValidated = ctx =>
        {
            try { Console.WriteLine($"[Jwt] Token validated for {ctx.Principal?.Identity?.Name ?? ctx.Principal?.FindFirst(System.IdentityModel.Tokens.Jwt.JwtRegisteredClaimNames.Sub)?.Value}"); } catch { }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// Register application services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IChallengeService, ChallengeService>();
// CORS - permissive for Development to avoid preflight blocks while developing
builder.Services.AddCors(options =>
{
    if (builder.Environment.IsDevelopment())
    {
        options.AddPolicy("DevCors", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
    }
    else
    {
        options.AddPolicy("DevCors", policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
    }
});
// Health checks
builder.Services.AddHealthChecks()
    .AddCheck<DbHealthCheck>("Database.Liveness")
    .AddCheck<DbReadyHealthCheck>("Database.Readiness");

// Prometheus metrics (HTTP request metrics) - middleware is added later with UseHttpMetrics
// OpenAPI / Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "ChallengeTracker API", Version = "v1" });

    // JWT Bearer config for Swagger
    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Enter 'Bearer {token}'",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    };

    c.AddSecurityDefinition("Bearer", securityScheme);
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, new string[] { } }
    });
});

var app = builder.Build();

// Apply migrations and seed in Development
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<AppDbContext>();
        db.Database.Migrate();
        DbSeeder.Seed(db);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

// Enable CORS for dev UI
app.UseCors("DevCors");
app.UseAuthentication();
// Log authentication state early for debugging auth issues
app.Use(async (context, next) =>
{
    var isAuth = context.User?.Identity?.IsAuthenticated ?? false;
    var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("Incoming {Method} {Path} - Authenticated: {Auth}", context.Request.Method, context.Request.Path, isAuth);
    await next();
});
app.UseAuthorization();

app.MapGet("/", () => "Hello World!");

// Swagger
app.UseSwagger();
app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "ChallengeTracker API v1"));

// Map endpoints
app.MapAuth();
app.MapChallenges();
// user endpoints
app.MapGet("/users", async ([FromServices] IUserService svc) => Results.Ok(await svc.ListAsync()));
app.MapGet("/users/{id:int}", async ([FromServices] IUserService svc, int id) =>
{
    var u = await svc.GetByIdAsync(id);
    return u == null ? Results.NotFound() : Results.Ok(u);
});

// Prometheus metrics middleware and endpoint
app.UseHttpMetrics();
app.MapMetrics();

// Health endpoints (mapped via extension to keep Program.cs tidy)
app.MapHealthEndpoints();

// Expose OpenAPI JSON at a stable path
app.MapGet("/openapi/v1.json", () => Results.Redirect("/swagger/v1/swagger.json"));

app.Run();
