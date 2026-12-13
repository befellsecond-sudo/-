using InspectionBooking.Dtos;
using InspectionBooking.Services;
using Microsoft.AspNetCore.Mvc;

namespace InspectionBooking.Controllers;

[ApiController]
[Route("api/tickets")]
public sealed class TicketsController(TicketService tickets) : ControllerBase
{
    [HttpGet]
    public Task<IReadOnlyList<TicketResponse>> GetTickets(CancellationToken cancellationToken) =>
        tickets.GetTicketsAsync(cancellationToken);

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponse>> GetTicket(int id, CancellationToken cancellationToken)
    {
        var ticket = await tickets.GetTicketAsync(id, cancellationToken);
        if (ticket is null)
        {
            return NotFound();
        }

        return ticket;
    }

    [HttpPost]
    public async Task<ActionResult<TicketResponse>> CreateTicket(
        CreateTicketRequest request, CancellationToken cancellationToken)
    {
        var result = await tickets.CreateAsync(request, cancellationToken);
        if (result.Ticket is { } ticket)
        {
            return CreatedAtAction(nameof(GetTicket), new { id = ticket.Id }, ticket);
        }

        return ToProblem(result.Error!);
    }

    [HttpPatch("{id:int}/assignee")]
    public async Task<ActionResult<TicketResponse>> AssignTicket(
        int id, AssignTicketRequest request, CancellationToken cancellationToken) =>
        ToUpdateResponse(await tickets.AssignAsync(id, request.AssigneeUserId, cancellationToken));

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<TicketResponse>> ChangeTicketStatus(
        int id, ChangeTicketStatusRequest request, CancellationToken cancellationToken) =>
        ToUpdateResponse(await tickets.ChangeStatusAsync(id, request.Status, cancellationToken));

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
