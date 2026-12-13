using InspectionBooking.Dtos;

namespace InspectionBooking.Services;

public enum TicketErrorKind
{
    InvalidData,
    Forbidden,
    NotFound,
    Conflict
}

public sealed record TicketError(TicketErrorKind Kind, string Message);

public sealed record TicketChangeResult(TicketResponse? Ticket, TicketError? Error)
{
    internal static TicketChangeResult Success(TicketResponse ticket) => new(ticket, null);

    internal static TicketChangeResult Failure(TicketErrorKind kind, string message) =>
        new(null, new TicketError(kind, message));
}
