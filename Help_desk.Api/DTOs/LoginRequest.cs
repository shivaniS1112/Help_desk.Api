using System.ComponentModel.DataAnnotations;

namespace Help_desk.Api.DTOs;

public class LoginRequest
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}
