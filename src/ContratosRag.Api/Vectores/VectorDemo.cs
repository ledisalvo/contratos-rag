using Npgsql;
using Pgvector;

namespace ContratosRag.Api.Vectores;

public record Resultado(string Texto, double Distancia);

/// <summary>Primer contacto con pgvector. En la sesión 3 lo reemplazan los fragmentos reales.</summary>
public class VectorDemo(NpgsqlConnection conn)
{
    public async Task CrearTablaAsync()
    {
        // Tabla temporal: vive lo que dura la conexión y no deja datos de prueba.
        await using var cmd = new NpgsqlCommand(
            "CREATE TEMP TABLE vectores_demo (id serial PRIMARY KEY, texto text NOT NULL, embedding vector(3) NOT NULL)",
            conn);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task GuardarAsync(string texto, float[] embedding)
    {
        await using var cmd = new NpgsqlCommand(
            "INSERT INTO vectores_demo (texto, embedding) VALUES ($1, $2)", conn);
        cmd.Parameters.AddWithValue(texto);
        cmd.Parameters.AddWithValue(new Vector(embedding));
        await cmd.ExecuteNonQueryAsync();
    }

    /// <summary>Devuelve los k textos más parecidos a la consulta, del más cercano al más lejano.</summary>
    public async Task<IReadOnlyList<Resultado>> BuscarAsync(float[] consulta, int k)
    {
        // TODO (Leo): una sola consulta SQL sobre vectores_demo.
        //   - Traé el texto y su distancia a la consulta.
        //   - Ordená por esa distancia y limitá a k.
        //   - Operadores de pgvector: <-> euclidiana, <=> coseno, <#> producto interno negativo.
        // Uno de los tests falla si elegís el operador equivocado: pensá por qué.
        await Task.CompletedTask;
        throw new NotImplementedException();
    }
}
