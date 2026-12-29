using ContratosRag.Api.Vectores;
using Npgsql;

namespace ContratosRag.Tests;

/// <summary>
/// Necesita la base levantada: docker compose up -d --wait.
/// Los vectores están escritos a mano. Cada posición representa un tema:
/// [rescisión, pagos, confidencialidad]. En un embedding real las dimensiones no se pueden leer así.
/// </summary>
public class VectorDemoTests : IAsyncLifetime
{
    private const string ConnectionStringLocal =
        "Host=127.0.0.1;Port=5432;Database=contratos;Username=contratos;Password=contratos_dev";

    private NpgsqlDataSource _dataSource = null!;
    private NpgsqlConnection _conn = null!;
    private VectorDemo _demo = null!;

    public async Task InitializeAsync()
    {
        var builder = new NpgsqlDataSourceBuilder(
            Environment.GetEnvironmentVariable("ConnectionStrings__Contratos") ?? ConnectionStringLocal);
        builder.UseVector();
        _dataSource = builder.Build();
        _conn = await _dataSource.OpenConnectionAsync();
        _demo = new VectorDemo(_conn);
        await _demo.CrearTablaAsync();
    }

    public async Task DisposeAsync()
    {
        if (_conn is not null) await _conn.DisposeAsync();
        if (_dataSource is not null) await _dataSource.DisposeAsync();
    }

    [Fact]
    public async Task Encuentra_el_texto_mas_parecido()
    {
        await _demo.GuardarAsync("Pago a 30 días", [0.1f, 0.9f, 0f]);
        await _demo.GuardarAsync("Preaviso de rescisión de 60 días", [0.9f, 0.1f, 0f]);
        await _demo.GuardarAsync("Deber de confidencialidad", [0f, 0.1f, 0.9f]);

        // "¿Con cuánta anticipación tengo que avisar para irme?"
        var resultados = await _demo.BuscarAsync([0.8f, 0.2f, 0f], k: 2);

        Assert.Equal(["Preaviso de rescisión de 60 días", "Pago a 30 días"], resultados.Select(r => r.Texto));
        Assert.True(resultados[0].Distancia < resultados[1].Distancia);
    }

    [Fact]
    public async Task Compara_direccion_y_no_magnitud()
    {
        await _demo.GuardarAsync("Mismo tema, vector largo", [10f, 1f, 0f]);
        await _demo.GuardarAsync("Otro tema, vector corto", [0.5f, 0.8f, 0f]);

        var resultado = Assert.Single(await _demo.BuscarAsync([1f, 0.1f, 0f], k: 1));

        Assert.Equal("Mismo tema, vector largo", resultado.Texto);
        Assert.Equal(0, resultado.Distancia, precision: 5);
    }
}
