# Health API

API ASP.NET Core con endpoint de health check.

## Requisitos

- .NET 8.0 SDK

## Ejecución

```bash
cd HealthApi
dotnet run
```

## Endpoints

### GET /health

Retorna el estado de la API.

**Respuesta:**
```json
{
  "status": "healthy",
  "timestamp": "2026-03-16T12:00:00.000Z",
  "version": "1.0.0"
}
```

## Ticket Jira

SCRUM-5: Añadir endpoint /health
