using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Help_desk.Api.Entities;

namespace Help_desk.Api.DTOs;

public class CreateUserRequest
{
    [Required, MaxLength(100)]
    public string FullName { get; set; } = "";

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = "";

    [Required, MinLength(8), MaxLength(100)]
    public string Password { get; set; } = "";

    [Required, JsonConverter(typeof(JsonStringEnumConverter))]
    public Role? Role { get; set; }
}