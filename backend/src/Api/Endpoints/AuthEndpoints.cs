using Api.Contracts;
using Api.Services;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace Api.Endpoints;

public static class AuthEndpoints
{
    public static RouteGroupBuilder MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth").WithTags("Auth");

        group.MapPost("/register", Register);
        group.MapPost("/login", Login);
        group.MapPost("/refresh", Refresh);

        return group;
    }

    private static async Task<Results<Ok<AuthResponse>, Conflict<string>, ValidationProblem>> Register(
        RegisterRequest request,
        AppDbContext db,
        TokenService tokenService)
    {
        if (await db.Members.AnyAsync(m => m.Email == request.Email))
            return TypedResults.Conflict("Ein Mitglied mit dieser E-Mail existiert bereits.");

        var member = new Member
        {
            Id = Guid.CreateVersion7(),
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            IsAdmin = !await db.Members.AnyAsync()
        };

        db.Members.Add(member);

        var refreshToken = tokenService.GenerateRefreshToken();
        member.RefreshTokenHash = TokenService.HashToken(refreshToken);
        member.RefreshTokenExpiresAtUtc = tokenService.GetRefreshTokenExpiration();

        await db.SaveChangesAsync();

        var response = new AuthResponse(
            tokenService.GenerateAccessToken(member),
            refreshToken,
            tokenService.GetAccessTokenExpiration(),
            ToDto(member));

        return TypedResults.Ok(response);
    }

    private static async Task<Results<Ok<AuthResponse>, UnauthorizedHttpResult>> Login(
        LoginRequest request,
        AppDbContext db,
        TokenService tokenService)
    {
        var member = await db.Members.FirstOrDefaultAsync(m => m.Email == request.Email);

        if (member is null || !BCrypt.Net.BCrypt.Verify(request.Password, member.PasswordHash))
            return TypedResults.Unauthorized();

        var refreshToken = tokenService.GenerateRefreshToken();
        member.RefreshTokenHash = TokenService.HashToken(refreshToken);
        member.RefreshTokenExpiresAtUtc = tokenService.GetRefreshTokenExpiration();

        await db.SaveChangesAsync();

        var response = new AuthResponse(
            tokenService.GenerateAccessToken(member),
            refreshToken,
            tokenService.GetAccessTokenExpiration(),
            ToDto(member));

        return TypedResults.Ok(response);
    }

    private static async Task<Results<Ok<AuthResponse>, UnauthorizedHttpResult>> Refresh(
        RefreshRequest request,
        AppDbContext db,
        TokenService tokenService)
    {
        var hash = TokenService.HashToken(request.RefreshToken);

        var member = await db.Members
            .FirstOrDefaultAsync(m => m.RefreshTokenHash == hash
                                      && m.RefreshTokenExpiresAtUtc > DateTime.UtcNow);

        if (member is null)
            return TypedResults.Unauthorized();

        var newRefreshToken = tokenService.GenerateRefreshToken();
        member.RefreshTokenHash = TokenService.HashToken(newRefreshToken);
        member.RefreshTokenExpiresAtUtc = tokenService.GetRefreshTokenExpiration();

        await db.SaveChangesAsync();

        var response = new AuthResponse(
            tokenService.GenerateAccessToken(member),
            newRefreshToken,
            tokenService.GetAccessTokenExpiration(),
            ToDto(member));

        return TypedResults.Ok(response);
    }

    private static MemberDto ToDto(Member member) => new(
        member.Id,
        member.FirstName,
        member.LastName,
        member.Email,
        member.IsAdmin,
        member.CreatedAtUtc);
}
