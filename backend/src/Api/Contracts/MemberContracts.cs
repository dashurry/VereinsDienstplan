using System.ComponentModel.DataAnnotations;

namespace Api.Contracts;

public record UpdateMemberRequest(
    [Required, MaxLength(100)] string FirstName,
    [Required, MaxLength(100)] string LastName,
    [Required, EmailAddress, MaxLength(256)] string Email,
    bool IsAdmin);
