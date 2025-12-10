using ChallengTracker.Application.Interfaces;
using ChallengTracker.Dtos.Auth;
using ChallengTracker.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ChallengTracker.Api.Endpoints
{
    public static class AuthEndpoints
    {
        public static void MapAuth(this WebApplication app)
        {
            var group = app.MapGroup("/auth");

            group.MapPost("/register", async ([FromServices] IAuthService auth, [FromBody] RegisterRequest req) =>
            {
                try
                {
                    var result = await auth.RegisterAsync(req);
                    return Results.Ok(result);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Registration failed");
                }
            });

            group.MapPost("/login", async ([FromServices] IAuthService auth, [FromBody] LoginRequest req) =>
            {
                try
                {
                    var result = await auth.LoginAsync(req);
                    return Results.Ok(result);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Login failed");
                }
            });

            group.MapGet("/me", ([FromServices] AppDbContext db, ClaimsPrincipal user) =>
            {
                if (!user.Identity?.IsAuthenticated ?? true)
                    return Results.Unauthorized();

                var idClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null) return Results.Unauthorized();

                if (!int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();

                var userEntity = db.Users.Find(userId);
                if (userEntity == null) return Results.NotFound();

                return Results.Ok(new { userEntity.Id, userEntity.DisplayName, userEntity.Email });
            }).RequireAuthorization();
        }
    }
}
