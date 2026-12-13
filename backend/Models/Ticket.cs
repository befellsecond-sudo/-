namespace InspectionBooking.Models;

internal sealed record Ticket(
    int Id,
    string Number,
    string Title,
    int InspectionTypeId,
    string Description,
    string Status,
    int CreatedByUserId,
    int? AssigneeUserId,
    DateTimeOffset CreatedAt);
