using System.Text.Json.Serialization;

namespace InspectionBooking.Dtos;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record AssignTicketRequest(
    [property: JsonNumberHandling(JsonNumberHandling.Strict)] int AssigneeUserId);
