using System.Security.Cryptography.X509Certificates;
using Core.Enums;

namespace Application.DTOs;

public class UserBasicResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserRoles Role { get; set; }
}

public class UserResponseWithDetails : UserBasicResponse
{
    public string Phone { get; set; } = string.Empty;
    public string? Address { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class UserResWithCompleteDetails : UserResponseWithDetails
{
    public int FailedLoginAttempts { get; set; }
    public DateTime LockoutEndDate { get; set; }
}

public class UserCreationRequest
{
    public string FirstName { get; set; }
    public string? LastName { get; set; }
    public string Email { get; set; }
    public UserRoles Role { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string Phone { get; set; }
    public string? Address { get; set; }
}

public class UserUpdateRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public UserRoles Role { get; set; }
    public string Password { get; set; }
    public string ConfirmPassword { get; set; }
    public string Phone { get; set; }
    public string? Address { get; set; }
}
