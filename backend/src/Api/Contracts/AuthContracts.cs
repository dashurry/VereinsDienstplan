using System.ComponentModel.DataAnnotations;

namespace Api.Contracts;

public record RegisterRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MinLength(8)] string Password);

public record LoginRequest(
    [Required, EmailAddress] string Email,
    [Required] string Password);

public record RefreshRequest(
    [Required] string RefreshToken);

public record AuthResponse(
    string AccessToken,
    string RefreshToken,
    DateTime ExpiresAtUtc,
    MemberDto Member);

public record MemberDto(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    bool IsAdmin,
    DateTime CreatedAtUtc);
