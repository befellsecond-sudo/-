using System.Text.Json.Serialization;

namespace InspectionBooking.Dtos;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record CreateTicketRequest(
    string? Title,
    [property: JsonNumberHandling(JsonNumberHandling.Strict)] int InspectionTypeId,
    string? Description);
