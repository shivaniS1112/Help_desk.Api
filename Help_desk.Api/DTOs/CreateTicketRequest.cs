using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Help_desk.Api.Entities;

namespace Help_desk.Api.DTOs
{
    public class CreateTicketRequest
    {
        [Required,MaxLength(200)]
        public string Title { get; set; }="";

        [Required, MaxLength(4000)]
        public string description { get; set; } = "";

        [EnumDataType(typeof(Priority))]
        [JsonConverter(typeof(JsonStringEnumConverter))]

        public Priority Priority { get; set; } = Priority.Medium;

    }
}
