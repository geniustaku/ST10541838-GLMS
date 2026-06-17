using System.ComponentModel.DataAnnotations;

namespace GLMS.Api.Dtos;

public class LoginRequest
{
    [Required] public string Username { get; set; } = string.Empty;
    [Required] public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
}

public class StatusChangeRequest
{
    [Required] public string NewStatus { get; set; } = string.Empty;
}
