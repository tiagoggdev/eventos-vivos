# EventosVivos

Sistema de reservas para eventos con backend .NET 10 + Angular 19. Arquitectura limpia por capas con CQRS, PostgreSQL, y despliegue en Azure.

## Enlaces

- **Frontend:** https://brave-river-00eee1e10-preview.centralus.7.azurestaticapps.net
- **API:** https://ev-eventosvivos-api-fvbmgafvd7g6hwb3.centralus-01.azurewebsites.net/api/venues

## Inicio rápido

```powershell
docker compose up -d
```

| Servicio | URL |
|----------|-----|
| Frontend | http://localhost |
| API | http://localhost:8080/api |
| pgAdmin | http://localhost:5050 (`admin@local.com` / `admin`) |

Para más detalle → [docs/guia-ejecucion-local.md](docs/guia-ejecucion-local.md)

## Documentación

| Documento | Descripción |
|-----------|-------------|
| [Arquitectura del sistema](docs/arquitectura-del-sistema.md) | Clean Architecture, stack tecnológico, decisiones técnicas, despliegue |
| [Documentación de pruebas](docs/test-documentation.md) | Pruebas de integración con xUnit + WebApplicationFactory |
| [Colección Postman](docs/EventosVivos.postman_collection.json) | Colección Postamn con pruebas ya preparadas para el back |
| [ERD](docs/eventosvivo-erd.drawio) | Diagrama de base de datos |
