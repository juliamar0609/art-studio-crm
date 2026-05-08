using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<IClientService, ClientService>();
var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

app.MapGet("/api/clients", async (AppDbContext db) =>
{
    return await db.Clients.ToListAsync();
});

app.MapGet("/api/clients/{id}/format", async (AppDbContext db, IClientService clientService, int id) =>
{
    var client = await db.Clients.FindAsync(id);
    if (client == null)
        return Results.NotFound("Клиент не найден");

    var formatted = clientService.FormatClient(client);
    return Results.Json(new { message = formatted });
});

app.MapGet("/api/config", (IConfiguration config) =>
{
    return new
    {
        appName = config["AppName"],
        version = config["Version"]
    };
});
app.MapGet("/", () => "Система для управления арт-студией");
app.Run();