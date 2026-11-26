using Monvri.Infrastructure;
using Monvri.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "Database connection string is missing.");

builder.Services.AddInfrastructure(connectionString);
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapGet("/health/db", async (
        MonvriDbContext db,
        CancellationToken cancellationToken) =>
    {
        var isConnected = await db.Database
            .CanConnectAsync(cancellationToken);

        if (isConnected)
        {
            return Results.Ok(new
            {
                status = "healthy",
                database = "PostgreSQL"
            });
        }

        return Results.StatusCode(503);
    });
}

app.Run();
