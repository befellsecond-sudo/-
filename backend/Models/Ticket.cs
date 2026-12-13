namespace InspectionBooking.Models;

public sealed class Ticket
{
    public int Id { get; init; }
    public required string Number { get; init; }
    public required string Title { get; init; }
    public required string Description { get; init; }
    public string Status { get; set; } = TicketStatus.New;
    public int InspectionTypeId { get; init; }
    public int CreatedByUserId { get; init; }
    public int? AssigneeUserId { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public InspectionType InspectionType { get; init; } = null!;
    public User? Assignee { get; set; }
}
