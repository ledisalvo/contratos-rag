# contratos-rag

Asistente que responde preguntas sobre contratos y cita el documento y el fragmento de donde sale cada dato. Si la respuesta no está en los documentos, lo dice.

Proyecto de aprendizaje, en construcción. Todos los contratos son ficticios.

## Requisitos

- .NET SDK 10
- Docker con Compose

## Levantar el proyecto

```
docker compose up -d --wait
dotnet run --project src/ContratosRag.Api
```

`http://localhost:5289/health` devuelve la versión de pgvector instalada.

## Tests

Con la base levantada:

```
dotnet test
```
