using InspectionBooking.Dtos;
using InspectionBooking.Models;

namespace InspectionBooking.Services;

public sealed class TicketService
{
    private const int DemoReceiverId = 3;

    private static readonly IReadOnlyDictionary<int, string> InspectionTypes = new Dictionary<int, string>
    {
        [2] = "Осмотр легкового автомобиля",
        [3] = "Осмотр лёгкого грузового автомобиля"
    };

    private static readonly IReadOnlyDictionary<int, string> Experts = new Dictionary<int, string>
    {
        [5] = "expert.demo",
        [6] = "expert.second"
    };

    private readonly object sync = new();
    private readonly Dictionary<int, Ticket> tickets = new();
    private int nextId = 1;

    public IReadOnlyList<TicketResponse> GetTickets()
    {
        lock (sync)
        {
            return tickets.Values.OrderBy(ticket => ticket.Id).Select(ToResponse).ToArray();
        }
    }

    public TicketResponse? GetTicket(int id)
    {
        lock (sync)
        {
            return tickets.TryGetValue(id, out var ticket) ? ToResponse(ticket) : null;
        }
    }

    public TicketChangeResult Create(CreateTicketRequest request)
    {
        var title = request.Title?.Trim();
        if (title is null || title.Length is < 5 or > 80)
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData,
                "Введите заголовок длиной от 5 до 80 символов.");
        }

        var description = request.Description;
        if (description is null || description.Length is < 10 or > 500)
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData,
                "Введите описание длиной от 10 до 500 символов.");
        }

        if (!InspectionTypes.ContainsKey(request.InspectionTypeId))
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData,
                "Выберите существующий вид осмотра.");
        }

        lock (sync)
        {
            var id = nextId++;
            var ticket = new Ticket(id, FormattableString.Invariant($"TO-{id:D6}"), title,
                request.InspectionTypeId, description, TicketStatus.New, DemoReceiverId, null,
                DateTimeOffset.UtcNow);
            tickets.Add(id, ticket);
            return TicketChangeResult.Success(ToResponse(ticket));
        }
    }

    public TicketChangeResult Assign(int id, int assigneeUserId)
    {
        if (!Experts.ContainsKey(assigneeUserId))
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData,
                "Укажите идентификатор существующего эксперта.");
        }

        lock (sync)
        {
            if (!tickets.TryGetValue(id, out var ticket))
            {
                return TicketChangeResult.Failure(TicketErrorKind.NotFound, "Заявка не найдена.");
            }

            if (ticket.Status != TicketStatus.New || ticket.AssigneeUserId is not null)
            {
                return TicketChangeResult.Failure(TicketErrorKind.Conflict,
                    "Эксперта можно назначить только на новую заявку без исполнителя.");
            }

            var assigned = ticket with { AssigneeUserId = assigneeUserId };
            tickets[id] = assigned;
            return TicketChangeResult.Success(ToResponse(assigned));
        }
    }

    public TicketChangeResult ChangeStatus(int id, string? status)
    {
        if (!TicketStatus.IsKnown(status))
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData, "Неизвестный статус заявки.");
        }

        lock (sync)
        {
            if (!tickets.TryGetValue(id, out var ticket))
            {
                return TicketChangeResult.Failure(TicketErrorKind.NotFound, "Заявка не найдена.");
            }

            if (status != TicketStatus.InProgress || ticket.Status != TicketStatus.New)
            {
                return TicketChangeResult.Failure(TicketErrorKind.Conflict,
                    "Доступен только переход из New в InProgress.");
            }

            if (ticket.AssigneeUserId is null)
            {
                return TicketChangeResult.Failure(TicketErrorKind.Conflict,
                    "Сначала назначьте эксперта.");
            }

            var started = ticket with { Status = TicketStatus.InProgress };
            tickets[id] = started;
            return TicketChangeResult.Success(ToResponse(started));
        }
    }

    private static TicketResponse ToResponse(Ticket ticket) => new(
        ticket.Id,
        ticket.Number,
        ticket.Title,
        ticket.InspectionTypeId,
        InspectionTypes[ticket.InspectionTypeId],
        ticket.Description,
        ticket.Status,
        ticket.CreatedByUserId,
        ticket.AssigneeUserId,
        ticket.AssigneeUserId is int expertId ? Experts[expertId] : null,
        ticket.CreatedAt);
}
