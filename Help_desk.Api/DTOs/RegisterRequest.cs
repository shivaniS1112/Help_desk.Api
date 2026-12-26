using System.ComponentModel.DataAnnotations;

namespace Help_desk.Api.DTOs;

public class RegisterRequest
{
    [Required, MaxLength(150)]
    public string CompanyName { get; set; } = "";

    [Required, MaxLength(100)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = "";

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = "";
}