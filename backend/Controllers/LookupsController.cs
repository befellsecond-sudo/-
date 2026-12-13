using InspectionBooking.Auth;
using InspectionBooking.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InspectionBooking.Controllers;

[ApiController]
[Authorize(Roles = Roles.Receiver)]
[Route("api")]
public sealed class LookupsController(AppDbContext db) : ControllerBase
{
    [HttpGet("inspection-types")]
    public async Task<IActionResult> GetInspectionTypes(CancellationToken cancellationToken) =>
        Ok(await db.InspectionTypes.AsNoTracking().OrderBy(type => type.Id)
            .Select(type => new { type.Id, type.Name }).ToListAsync(cancellationToken));

    [HttpGet("experts")]
    public async Task<IActionResult> GetExperts(CancellationToken cancellationToken) =>
        Ok(await db.Users.AsNoTracking().Where(user => user.Role == Roles.Expert)
            .OrderBy(user => user.Id).Select(user => new { user.Id, user.Login }).ToListAsync(cancellationToken));
}
