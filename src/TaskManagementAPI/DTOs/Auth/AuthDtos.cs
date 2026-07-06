using System.ComponentModel.DataAnnotations;

namespace TaskManagementAPI.DTOs.Auth;

public record RegisterRequest(
    [Required][MaxLength(100)] string FullName,
    [Required][EmailAddress][MaxLength(150)] string Email,
    [Required][MinLength(6)] string Password
);

public record LoginRequest(
    [Required][EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponse(
    string Token,
    string FullName,
    string Email,
    DateTime ExpiresAt
);
