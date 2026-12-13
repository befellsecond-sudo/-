using System.Globalization;
using System.Security.Claims;

namespace InspectionBooking.Auth;

internal static class StaffIdentity
{
    public static int Id(ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!, CultureInfo.InvariantCulture);
}
