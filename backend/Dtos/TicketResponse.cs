namespace InspectionBooking.Dtos;

public sealed record TicketResponse(
    int Id,
    string Number,
    string Title,
    int InspectionTypeId,
    string InspectionTypeName,
    string Description,
    string Status,
    int CreatedByUserId,
    int? AssigneeUserId,
    string? AssigneeLogin,
    DateTimeOffset CreatedAt);
