using InspectionBooking.Dtos;
using InspectionBooking.Services;
using Microsoft.AspNetCore.Mvc;

namespace InspectionBooking.Controllers;

[ApiController]
[Route("api/tickets")]
public sealed class TicketsController(TicketService tickets) : ControllerBase
{
    [HttpGet]
    public IReadOnlyList<TicketResponse> GetTickets() => tickets.GetTickets();

    [HttpGet("{id:int}")]
    public ActionResult<TicketResponse> GetTicket(int id)
    {
        var ticket = tickets.GetTicket(id);
        if (ticket is null)
        {
            return NotFound();
        }

        return ticket;
    }

    [HttpPost]
    public ActionResult<TicketResponse> CreateTicket(CreateTicketRequest request)
    {
        var result = tickets.Create(request);
        if (result.Ticket is { } ticket)
        {
            return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
        }

        return ToProblem(result.Error!);
    }

    [HttpPatch("{id:int}/assignee")]
    public ActionResult<TicketResponse> AssignTicket(int id, AssignTicketRequest request) =>
        ToUpdateResponse(tickets.Assign(id, request.AssigneeUserId));

    [HttpPatch("{id:int}/status")]
    public ActionResult<TicketResponse> ChangeTicketStatus(int id, ChangeTicketStatusRequest request) =>
        ToUpdateResponse(tickets.ChangeStatus(id, request.Status));

    private ActionResult<TicketResponse> ToUpdateResponse(TicketChangeResult result)
    {
        if (result.Ticket is { } ticket)
        {
            return ticket;
        }

        return ToProblem(result.Error!);
    }

    private ObjectResult ToProblem(TicketError error)
    {
        var statusCode = error.Kind switch
        {
            TicketErrorKind.InvalidData => StatusCodes.Status400BadRequest,
            TicketErrorKind.NotFound => StatusCodes.Status404NotFound,
            TicketErrorKind.Conflict => StatusCodes.Status409Conflict,
            _ => throw new InvalidOperationException("Unknown ticket error.")
        };

        return Problem(statusCode: statusCode, detail: error.Message);
    }
}
