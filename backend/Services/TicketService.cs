using InspectionBooking.Auth;
using InspectionBooking.Data;
using InspectionBooking.Dtos;
using InspectionBooking.Models;
using Microsoft.EntityFrameworkCore;

namespace InspectionBooking.Services;

public sealed class TicketService(AppDbContext db)
{
    public async Task<IReadOnlyList<TicketResponse>> GetTicketsAsync(
        int? assigneeId, CancellationToken cancellationToken)
    {
        var query = WithLookups().AsNoTracking();
        if (assigneeId is int expertId)
        {
            query = query.Where(ticket => ticket.AssigneeUserId == expertId);
        }

        var tickets = await query.OrderBy(ticket => ticket.Id).ToListAsync(cancellationToken);
        return tickets.Select(ToResponse).ToArray();
    }

    public async Task<TicketResponse?> GetTicketAsync(int id, CancellationToken cancellationToken)
    {
        var ticket = await WithLookups().AsNoTracking()
            .SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
        return ticket is null ? null : ToResponse(ticket);
    }

    public async Task<TicketChangeResult> CreateAsync(
        CreateTicketRequest request, int creatorId, CancellationToken cancellationToken)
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

        var inspectionType = await db.InspectionTypes
            .SingleOrDefaultAsync(type => type.Id == request.InspectionTypeId, cancellationToken);
        if (inspectionType is null)
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData,
                "Выберите существующий вид осмотра.");
        }

        // Номер и ID используют одну последовательность PostgreSQL, в том числе при параллельных POST.
        var id = await db.Database
            .SqlQueryRaw<int>("SELECT nextval(pg_get_serial_sequence('tickets', 'id'))::integer AS \"Value\"")
            .SingleAsync(cancellationToken);
        var ticket = new Ticket
        {
            Id = id,
            Number = FormattableString.Invariant($"TO-{id:D6}"),
            Title = title,
            Description = description,
            InspectionTypeId = inspectionType.Id,
            InspectionType = inspectionType,
            CreatedByUserId = creatorId
        };
        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);
        return TicketChangeResult.Success(ToResponse(ticket));
    }

    public async Task<TicketChangeResult> AssignAsync(int id, int assigneeUserId, CancellationToken cancellationToken)
    {
        var expert = await db.Users
            .SingleOrDefaultAsync(user => user.Id == assigneeUserId && user.Role == Roles.Expert, cancellationToken);
        if (expert is null)
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData,
                "Укажите идентификатор существующего эксперта.");
        }

        var ticket = await WithLookups().SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
        if (ticket is null)
        {
            return TicketChangeResult.Failure(TicketErrorKind.NotFound, "Заявка не найдена.");
        }

        if (ticket.Status != TicketStatus.New || ticket.AssigneeUserId is not null)
        {
            return TicketChangeResult.Failure(TicketErrorKind.Conflict,
                "Эксперта можно назначить только на новую заявку без исполнителя.");
        }

        ticket.Assignee = expert;
        return await SaveChangeAsync(ticket, cancellationToken);
    }

    public async Task<TicketChangeResult> ChangeStatusAsync(
        int id, string? status, int expertId, CancellationToken cancellationToken)
    {
        var ticket = await WithLookups().SingleOrDefaultAsync(ticket => ticket.Id == id, cancellationToken);
        if (ticket is null)
        {
            return TicketChangeResult.Failure(TicketErrorKind.NotFound, "Заявка не найдена.");
        }

        if (ticket.AssigneeUserId != expertId)
        {
            return TicketChangeResult.Failure(TicketErrorKind.Forbidden,
                "Менять статус может только назначенный эксперт.");
        }

        if (!TicketStatus.IsKnown(status))
        {
            return TicketChangeResult.Failure(TicketErrorKind.InvalidData, "Неизвестный статус заявки.");
        }

        if (status != TicketStatus.InProgress || ticket.Status != TicketStatus.New)
        {
            return TicketChangeResult.Failure(TicketErrorKind.Conflict,
                "Доступен только переход из New в InProgress.");
        }

        ticket.Status = TicketStatus.InProgress;
        return await SaveChangeAsync(ticket, cancellationToken);
    }

    private async Task<TicketChangeResult> SaveChangeAsync(Ticket ticket, CancellationToken cancellationToken)
    {
        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return TicketChangeResult.Success(ToResponse(ticket));
        }
        catch (DbUpdateConcurrencyException)
        {
            return TicketChangeResult.Failure(TicketErrorKind.Conflict,
                "Заявка уже изменилась. Обновите список перед повторной попыткой.");
        }
    }

    private IQueryable<Ticket> WithLookups() => db.Tickets
        .Include(ticket => ticket.InspectionType)
        .Include(ticket => ticket.Assignee);

    private static TicketResponse ToResponse(Ticket ticket) => new(
        ticket.Id,
        ticket.Number,
        ticket.Title,
        ticket.InspectionTypeId,
        ticket.InspectionType.Name,
        ticket.Description,
        ticket.Status,
        ticket.CreatedByUserId,
        ticket.AssigneeUserId,
        ticket.Assignee?.Login,
        ticket.CreatedAt);
}
