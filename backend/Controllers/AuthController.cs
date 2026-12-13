using System.Globalization;
using System.Security.Claims;
using InspectionBooking.Auth;
using InspectionBooking.Data;
using InspectionBooking.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InspectionBooking.Controllers;

[ApiController]
[Authorize(Roles = Roles.Staff)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/auth")]
public sealed class AuthController(AppDbContext db, IPasswordHasher<User> passwordHasher) : ControllerBase
{
    [AllowAnonymous]
    [Consumes("application/json")]
    [HttpPost("login")]
    public async Task<ActionResult<StaffSession>> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var login = request.Login?.Trim();
        if (login is not { Length: > 0 and <= 128 } || request.Password is not { Length: > 0 and <= 256 } password)
        {
            return InvalidCredentials();
        }

        var user = await db.Users.SingleOrDefaultAsync(user => user.Login == login, cancellationToken);
        if (user?.PasswordHash is null)
        {
            return InvalidCredentials();
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return InvalidCredentials();
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            user.PasswordHash = passwordHasher.HashPassword(user, password);
            await db.SaveChangesAsync(cancellationToken);
        }

        var identity = new ClaimsIdentity(
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString(CultureInfo.InvariantCulture)),
                new Claim(ClaimTypes.Name, user.Login),
                new Claim(ClaimTypes.Role, user.Role)
            ],
            CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return new StaffSession(user.Id, user.Login, user.Role);
    }

    [HttpGet("me")]
    public StaffSession Me() => new(
        StaffIdentity.Id(User), User.Identity!.Name!, User.FindFirstValue(ClaimTypes.Role)!);

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    private ObjectResult InvalidCredentials() =>
        Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Неверный логин или пароль.");
}
