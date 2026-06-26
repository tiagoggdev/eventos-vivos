# Guía de Ejecución Local — EventosVivos

Este documento describe los pasos necesarios para ejecutar el proyecto EventosVivos en un entorno local de desarrollo.

---

## Requisitos Previos

- Docker Desktop

---

## Docker Compose

Ejecuta todos los servicios simultáneamente sin instalar dependencias adicionales.

Desde la raíz del proyecto:

```powershell
docker compose up -d
```

Esto inicia cuatro contenedores:

| Servicio | Puerto local | Descripción |
|---|---|---|
| PostgreSQL | 5432 | Base de datos |
| pgAdmin | 5050 | Interfaz administrativa de BD |
| API | 8080 | Backend .NET |
| Frontend | 80 | Aplicación Angular |

Una vez que los contenedores estén en ejecución:

- **Frontend:** http://localhost
- **API:** http://localhost:8080/api/events
- **pgAdmin:** http://localhost:5050 (usuario: admin@local.com, contraseña: admin)

Para detener los contenedores:

```powershell
docker compose down
```

Para eliminar también los volúmenes de datos:

```powershell
docker compose down -v
```

## Pruebas

Para ejecutar las pruebas del backend:

```powershell
dotnet test tests/EventosVivos.Tests
```

Las pruebas corren contra una base de datos en memoria y no requieren PostgreSQL ni ningún contenedor en ejecución.

---

## Notas

- La primera vez que la API se inicia, crea automáticamente el esquema de base de datos y llena los tres venues de referencia (Auditorio Central, Sala Norte, Arena Sur).
- El background service EventStatusUpdater revisa cada 60 segundos si hay eventos activos cuya fecha de fin ya expiró y los marca como completados.
- No hay autenticación. Los endpoints públicos están bajo `/api/` y los administrativos bajo `/api/admin/`.
