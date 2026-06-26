# Arquitectura del Sistema — EventosVivos

EventosVivos es un sistema de reservas desarrollado en .NET 10 con una arquitectura por capas inspirada en Clean Architecture. El código se organiza en cuatro proyectos dentro de una misma solución, cada uno con responsabilidades definidas y direcciones de dependencia explícitas. La capa más interna (Domain) no tiene dependencias externas y contiene las definiciones del negocio. La capa más externa (API) maneja HTTP y delega todo lo demás a las capas internas. El diseño prioriza la arquitectura limpia

## Stack Tecnológico

- **Lenguaje:** C# 13
- **Web framework:** ASP.NET Core
- **ORM:** Entity Framework Core 10
- **Base de datos:** PostgreSQL 17 (producción), InMemory (pruebas)
- **Mediador / CQRS:** MediatR
- **Validación:** FluentValidation
- **Tests:** xUnit, FluentAssertions
- **Frontend:** Angular 19 con Tailwind
- **Contenedores:** Docker Compose (PostgreSQL + pgAdmin + API + Frontend)

# Arquitectura del Backend

### Clean Architecture

Se eligió porque separa las responsabilidades en capas con dependencias unidireccionales. Domain define entidades y enums sin depender de nada, Application orquesta las reglas de negocio (handlers + FluentValidation) y puede probarse sin infraestructura, Infrastructure se encarga de la persistencia y servicios externos, y API solo maneja HTTP. Esto evita que la lógica de negocio se mezcle con controladores o con el ORM. Si en el futuro cambia la base de datos o el framework web, las reglas de negocio en Application no se modifican. Alternativas como N-tier clásico se descartaron porque mezclan dominio con infraestructura, y Vertical Slices habría sido excesivo para el alcance del proyecto.

La solución tiene cuatro proyectos ordenados del más interno al más externo:

- **EventosVivos.Domain**
- **EventosVivos.Application**
- **EventosVivos.Infrastructure**
- **EventosVivos.API**

---

## Validación

La validación tiene dos niveles. El primero es la validación de entrada con FluentValidation, ejecutada automáticamente por el ValidationBehaviour de MediatR antes de que cualquier handler se ejecute. Hay validadores para CreateEventCommandValidator y CreateReservationCommandValidator. El segundo nivel son las reglas de negocio validadas directamente dentro de cada handler, que lanzan BusinessRuleException si alguna se incumple.

## Manejo de Errores

El ExceptionHandlingMiddleware global captura todas las excepciones no manejadas y las mapea así:

- ValidationException → 400 Bad Request con errores por campo
- NotFoundException → 404 Not Found con nombre y clave de la entidad
- BusinessRuleException → 409 Conflict con el mensaje de la regla violada
- Cualquier otra excepción → 500 Internal Server Error

## Endpoints de la API

- `GET /api/events` — Listar eventos con filtros opcionales (tipo, fecha, venue, estado, título)
- `GET /api/events/{id}` — Detalle de un evento con disponibilidad actualizada
- `GET /api/venues` — Listar venues de referencia
- `POST /api/reservations` — Crear reserva (estado pendiente_pago)
- `PUT /api/reservations/{id}/cancel` — Cancelar reserva como usuario
- `POST /api/admin/events` — Crear evento (admin)
- `PUT /api/admin/events/{id}/cancel` — Cancelar evento (admin)
- `GET /api/admin/events/{id}/report` — Reporte de ocupación e ingresos
- `PUT /api/admin/reservations/{id}/pay` — Confirmar pago y generar código EV-######

Los endpoints públicos están bajo /api y los administrativos bajo /api/admin. No hay autenticación; la separación es conceptual

# Arquitectura del Frontend
### Feature-First
El proyecto tiene el nombre:
- **EventosVivos.Web** 

Se eligió Feature-First con Standalone Components porque es el enfoque moderno de Angular 19,  organiza el código por funcionalidad en lugar de por tipo técnico. Alternativas como NgModules tradicional se descartaron por estar deprecados, NgRx por ser excesivo para 8 pantallas sin estado compartido, y Reactive Forms porque los formularios del proyecto son simples.

El frontend es una SPA desarrollada en Angular 19. Se comunica con el backend a través de peticiones HTTP REST.

### Estructura de Carpetas

- **core/layouts/** — Layouts público y admin con header, nav y router-outlet
- **core/models/** — Interfaces compartidas: Event, Venue, Reservation, Report
- **core/services/** — Servicios HTTP: EventService, VenueService, ReservationService
- **features/events/** — Componentes de eventos: lista pública, lista admin, creación de evento, reporte
- **features/reservations/** — Componentes de reservas: formulario, cancelación, admin
- **features/venues/** — Componente de lista de venues
- **shared/components/** — Componentes reutilizables: alert, badge, card, empty-state, loading

### Componentes

Cada componente es standalone y vive en su propia carpeta con archivo .ts, .html y .css. Todos los estilos se aplican con clases de Tailwind en el template. Los componentes siguen un patrón consistente: inyectan el servicio por constructor, llaman al método correspondiente, manejan loading/error vía propiedades locales, y renderizan el resultado.

### Rutas

- `/events` — Lista pública de eventos con filtros
- `/events/:id/reserve` — Formulario de reserva
- `/venues` — Lista de venues
- `/reservations/cancel` — Cancelación de reserva
- `/admin/events` — Lista admin de eventos
- `/admin/events/new` — Creación de evento
- `/admin/events/:id/report` — Reporte de ocupación
- `/admin/reservations` — Gestión admin de reservas (pago/cancelación)

---

## Pruebas

El proyecto de tests contiene pruebas de integración que validan flujos completos. Cada prueba envía peticiones HTTP reales a una instancia en memoria de la API, usa una base de datos InMemory y verifica códigos de estado HTTP y JSONs. La fábrica de pruebas deshabilita el background service para evitar interferencias. 

Las pruebas cubren cinco métodos: el flujo feliz completo (crear evento, listar, reservar, pagar, reportar), cancelación con penalización dentro de 48h, todos los escenarios de rechazo, la restricción nocturna de fin de semana, y la prioridad de la regla de 24h sobre la regla de precio.

## Despliegue

**Localmente**
-   El sistema se despliega con Docker Compose con cuatro servicios: PostgreSQL (con health check), pgAdmin, la API de .NET  y el frontend Angular.

**Cloud**
-   El sistema está desplegado en Microsoft Azure utilizando tres servicios administrados. El backend .NET 10 corre en Azure App Service (plan B1 Basic, Linux, 1 vCore, 1.75 GB RAM). El frontend Angular se sirve desde Azure Static Web Apps. La base de datos PostgreSQL está en Azure Database for PostgreSQL Flexible Server (SKU Burstable B1ms, 1 vCore, 2 GB RAM, 32 GB almacenamiento).
-   La conexión a la base de datos se configura mediante una cadena de conexión en las variables de entorno del App Service.
-   El esquema se crea automáticamente al iniciar la aplicación con `EnsureCreated()`. El background service `EventStatusUpdater` corre dentro del mismo proceso del App Service y actualiza el estado de los eventos cada minuto.
-   No se utiliza Docker Compose en el despliegue de producción (costo/complejidad), los contenedores Docker existen únicamente para desarrollo local. Las URLs de los servicios en producción son las siguientes:

    - **Frontend:** `https://ev-frontend-xxxxx.azurestaticapps.net`
    - **Backend API:** `https://ev-eventosvivos-api.azurewebsites.net`
    - **Base de datos:** `evbd-postgres.postgres.database.azure.com:5432`


## Decisiones Técnicas

No se implementaron repositorios explícitos con IRepository ni UnitOfWork. Entity Framework Core ya provee estos patrones a través de DbSet y SaveChangesAsync. Crear una capa adicional de interfaces de repositorio habría añadido abstracción sin beneficio real para un proyecto con un solo proveedor de datos. Si en el futuro se necesitaran múltiples fuentes de datos, se introducirían en ese momento.

El background service usa un intervalo fijo de un minuto ya que se espera que el equipo de Ceiba revise la prueba en tiempos cortos.

No hay capa de autenticación ni autorización. Los requerimientos funcionales no la mencionan, por lo que se decidió no incluirla. Aunque se pudo implementar como valor agregado, se prefirió invertir ese tiempo en el despliegue a la nube con Azure, priorizando la disponibilidad del sistema sobre una funcionalidad no solicitada.

