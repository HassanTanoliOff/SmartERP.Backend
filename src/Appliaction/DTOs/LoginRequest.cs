using Core.Enums;

namespace Application.DTOs;

public class LoginRequest
{
    public int UserId { get; set; }
    public UserRoles Role { get; set; } = UserRoles.Anonymous;
    public string? Email { get; set; }
}
