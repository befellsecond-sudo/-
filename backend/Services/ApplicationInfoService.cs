using InspectionBooking.Models;

namespace InspectionBooking.Services;

public sealed class ApplicationInfoService(IHostEnvironment environment) : IApplicationInfoService
{
    public ApplicationInfo GetInfo() => new(
        "Электронная запись на технический осмотр",
        environment.EnvironmentName,
        "ЛР7");
}
