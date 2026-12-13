using InspectionBooking.Models;
using InspectionBooking.Services;
using Microsoft.AspNetCore.Mvc;

namespace InspectionBooking.Controllers;

[ApiController]
[Route("info")]
public sealed class InfoController(IApplicationInfoService applicationInfo) : ControllerBase
{
    [HttpGet]
    public ActionResult<ApplicationInfo> Get() => applicationInfo.GetInfo();
}
