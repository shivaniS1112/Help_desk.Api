using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Help_desk.Api.Entities;

namespace Help_desk.Api.DTOs;

public class UpdateStatusRequest
{
    [Required]
    [EnumDataType(typeof(TicketStatus))]
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TicketStatus? Status { get; set; }
}