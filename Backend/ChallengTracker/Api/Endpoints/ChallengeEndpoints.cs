using ChallengTracker.Application.Interfaces;
using ChallengTracker.Dtos.Challenges;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace ChallengTracker.Api.Endpoints
{
    public static class ChallengeEndpoints
    {
        public static void MapChallenges(this WebApplication app)
        {
            var group = app.MapGroup("/challenges");

            group.MapGet("", async ([FromServices] IChallengeService svc, HttpContext ctx, [FromQuery] string? visibility, [FromQuery] string? status) =>
            {
                int? viewerId = null;
                if (ctx.User?.Identity?.IsAuthenticated == true)
                {
                    var idClaim = ctx.User.FindFirst(ClaimTypes.NameIdentifier) ?? ctx.User.FindFirst(JwtRegisteredClaimNames.Sub);
                    if (idClaim != null && int.TryParse(idClaim.Value, out var uid)) viewerId = uid;
                }
                var list = await svc.ListAsync(viewerId, visibility, status);
                return Results.Ok(list);
            });

            group.MapGet("/{id:int}", async ([FromServices] IChallengeService svc, int id) =>
            {
                var c = await svc.GetByIdAsync(id);
                return c == null ? Results.NotFound() : Results.Ok(c);
            });

            group.MapPost("", [Authorize] async ([FromServices] IChallengeService svc, CreateChallengeRequest req, ClaimsPrincipal user) =>
            {
                // Support both mapped and raw 'sub' claim formats
                var idClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();

                try
                {
                    var created = await svc.CreateAsync(req, userId);
                    return Results.Created($"/challenges/{created.Id}", created);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Create challenge failed");
                }
            });

            group.MapPost("/{id:int}:start", [Authorize] async ([FromServices] IChallengeService svc, int id, ClaimsPrincipal user) =>
            {
                var idClaim = user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();
                try
                {
                    await svc.StartAsync(id, userId);
                    return Results.Ok();
                }
                catch (UnauthorizedAccessException uex)
                {
                    return Results.Problem(detail: uex.Message, statusCode: 403, title: "Forbidden");
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Start failed");
                }
            });

            group.MapPost("/{id:int}:complete", [Authorize] async ([FromServices] IChallengeService svc, int id, ClaimsPrincipal user) =>
            {
                var idClaim = user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();
                try
                {
                    await svc.CompleteAsync(id, userId);
                    return Results.Ok();
                }
                catch (UnauthorizedAccessException uex)
                {
                    return Results.Problem(detail: uex.Message, statusCode: 403, title: "Forbidden");
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Complete failed");
                }
            });

            // Update challenge (owner only)
            group.MapPut("/{id:int}", [Authorize] async ([FromServices] IChallengeService svc, int id, Dtos.Challenges.UpdateChallengeRequest req, ClaimsPrincipal user) =>
            {
                var idClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();
                try
                {
                    var updated = await svc.UpdateAsync(id, req, userId);
                    return Results.Ok(updated);
                }
                catch (UnauthorizedAccessException uex)
                {
                    return Results.Problem(detail: uex.Message, statusCode: 403, title: "Forbidden");
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Update failed");
                }
            }).RequireAuthorization();

            // Delete challenge (owner only)
            group.MapDelete("/{id:int}", [Authorize] async ([FromServices] IChallengeService svc, int id, ClaimsPrincipal user) =>
            {
                var idClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();
                try
                {
                    await svc.DeleteAsync(id, userId);
                    return Results.Ok();
                }
                catch (UnauthorizedAccessException uex)
                {
                    return Results.Problem(detail: uex.Message, statusCode: 403, title: "Forbidden");
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Delete failed");
                }
            }).RequireAuthorization();

            // Change status (owner only) - accepts JSON { status: 'Open'|'Running'|'Completed' }
            group.MapPatch("/{id:int}/status", [Authorize] async ([FromServices] IChallengeService svc, int id, Dtos.Challenges.ChangeStatusRequest req, ClaimsPrincipal user) =>
            {
                var idClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();
                try
                {
                    await svc.ChangeStatusAsync(id, req.Status, userId);
                    return Results.Ok();
                }
                catch (UnauthorizedAccessException uex)
                {
                    return Results.Problem(detail: uex.Message, statusCode: 403, title: "Forbidden");
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Change status failed");
                }
            }).RequireAuthorization();

            // Join a public challenge
            group.MapPost("/{id:int}/join", [Authorize] async ([FromServices] IChallengeService svc, int id, ClaimsPrincipal user) =>
            {
                var idClaim = user.FindFirst(ClaimTypes.NameIdentifier) ?? user.FindFirst(JwtRegisteredClaimNames.Sub);
                if (idClaim == null || !int.TryParse(idClaim.Value, out var userId)) return Results.Unauthorized();
                try
                {
                    await svc.JoinAsync(id, userId);
                    return Results.Ok();
                }
                catch (InvalidOperationException ex)
                {
                    return Results.Problem(detail: ex.Message, statusCode: 400, title: "Join failed");
                }
            }).RequireAuthorization();
        }
    }
}
