using System.Text.Json.Serialization;

namespace InspectionBooking.Dtos;

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ChangeTicketStatusRequest(string? Status);
