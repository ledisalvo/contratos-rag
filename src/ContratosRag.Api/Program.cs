using Npgsql;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Contratos")
    ?? throw new InvalidOperationException("Falta ConnectionStrings:Contratos.");

builder.Services.AddSingleton(_ =>
{
    var dataSourceBuilder = new NpgsqlDataSourceBuilder(connectionString);
    dataSourceBuilder.UseVector(); // le enseña a Npgsql el tipo vector
    return dataSourceBuilder.Build();
});

var app = builder.Build();

app.MapGet("/health", async (NpgsqlDataSource db, CancellationToken ct) =>
{
    await using var cmd = db.CreateCommand("SELECT extversion FROM pg_extension WHERE extname = 'vector'");
    var version = (string?)await cmd.ExecuteScalarAsync(ct);

    return version is null
        ? Results.Problem("La extensión vector no está instalada.")
        : Results.Ok(new { estado = "ok", pgvector = version });
});

app.Run();
