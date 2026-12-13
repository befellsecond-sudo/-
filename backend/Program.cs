using InspectionBooking.Middleware;
using InspectionBooking.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<TicketService>();
builder.Services.AddSingleton<IApplicationInfoService, ApplicationInfoService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseRouting();
app.UseMiddleware<ApiExceptionMiddleware>();

app.MapGet("/health", () => "ok");
app.MapControllers();

app.Run();
