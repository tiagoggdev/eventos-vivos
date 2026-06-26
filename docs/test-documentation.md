# Documentación Pruebas de integración — EventosVivos

> Framework: xUnit + FluentAssertions + WebApplicationFactory

---

## Suites de Pruebas: Pruebas de Integración (Nivel API)

### 1. `HappyPath_FullFlow`

| Atributo | Valor |
|---|---|
| **Archivo** | `tests/EventosVivos.Tests/RfTests.cs` |
| **Tipo** | Integración — flujo feliz completo vía HTTP |
| **RFs cubiertos** | RF-01, RF-02, RF-03, RF-04, RF-06 |
| **RNs cubiertas** | RN-01 (capacidad ≤ venue), RN-04 (>1h antes del evento), RN-05 (≤10 tickets si >$100) |

#### Flujo

```
POST /api/admin/events        → 201 Created  (RF-01: crear evento)
GET  /api/events?type=...     → 200 OK       (RF-02: listar con filtro)
POST /api/reservations        → 201 Created  (RF-03: reservar 3 entradas)
PUT  /api/admin/reservations/{id}/pay → 200 OK (RF-04: confirmar pago, código EV-XXXXXX)
GET  /api/admin/events/{id}/report → 200 OK  (RF-06: verificar métricas)
```

#### Aserciones

| Paso | Aserción |
|---|---|
| Crear evento | Status 201, título coincide, estado `activo` |
| Listar eventos | Status 200, el evento está en la lista |
| Reservar entradas | Status 201, estado `pendiente_pago`, cantidad 3 |
| Confirmar pago | Status 200, estado `confirmada`, código `EV-??????` |
| Reporte ocupación | `TotalSold=3`, `TotalCapacity=100`, `TotalLost=0`, `TotalAvailable=97`, `OccupancyPercentage=3.0%`, `TotalRevenue=225.00` |

---

### 2. `Cancel_Within48h_LostTickets`

| Atributo | Valor |
|---|---|
| **Archivo** | `tests/EventosVivos.Tests/RfTests.cs` |
| **Tipo** | Integración — flujo de cancelación con penalización |
| **RFs cubiertos** | RF-05, RF-06 |
| **RNs cubiertas** | RN-07 (cancelar <48h → entradas marcadas como perdidas) |

#### Flujo

```
POST /api/admin/events        → evento que inicia en 12h (ventana de penalización)
POST /api/reservations        → reservar 4 entradas
PUT  /api/admin/reservations/{id}/pay → confirmar pago
PUT  /api/reservations/{id}/cancel   → cancelar (< 48h → aplica RN-07)
GET  /api/admin/events/{id}/report   → verificar entradas perdidas
```

#### Aserciones

| Paso | Aserción |
|---|---|
| Cancelar reserva | Status 200, estado `cancelada`, `LostTickets=4`, `CanceledAt` no nulo |
| Reporte ocupación | `TotalSold=0` (sin confirmadas activas), `TotalLost=4`, `TotalAvailable=16` (capacidad 20) |

#### Significado de negocio

Cuando una reserva confirmada se cancela con menos de 48 horas antes del evento, las entradas **no se liberan** para reventa. Aparecen como `TotalLost` en el reporte. Esto evita sobreventas de último minuto.

---

### 3. `BusinessRule_Validations_AllRejected`

| Atributo | Valor |
|---|---|
| **Archivo** | `tests/EventosVivos.Tests/RfTests.cs` |
| **Tipo** | Integración — múltiples escenarios de validación |
| **RFs cubiertos** | RF-01, RF-03, RF-05 |
| **RNs cubiertas** | RN-01 (capacidad), RN-02 (superposición de venue), RN-04 (reserva tardía) |

#### Escenarios

| # | Escenario | Qué ocurre | Status esperado |
|---|---|---|---|
| 3a | **Sobreventa** — Evento capacidad 10, reservar 6 (ok), luego reservar 6 otra vez | Solo 4 disponibles, la solicitud excede | 409 Conflict |
| 3b | **Superposición de venue** — Dos eventos en el mismo venue con horarios que se solapan | El segundo evento viola RN-02 | 409 Conflict |
| 3c | **Reserva tardía** — Evento inicia en < 1h, intentar reservar | RN-04 bloquea la reserva | 409 Conflict |
| 3d | **Cancelar pendiente de pago** — Reserva en estado `pendiente_pago`, intentar cancelar | Solo reservas `confirmada` pueden cancelarse | 409 Conflict |

---

### 4. `Weekend_NightRestriction_RN03`

| Atributo | Valor |
|---|---|
| **Archivo** | `tests/EventosVivos.Tests/RfTests.cs` |
| **Tipo** | Integración — restricción de horario nocturno en fin de semana |
| **RFs cubiertos** | RF-01 |
| **RNs cubiertas** | RN-03 (eventos en fin de semana no pueden iniciar después de las 22:00 hora Colombia) |

#### Escenarios

| # | Escenario | Hora UTC | Hora Bogotá | Status esperado |
|---|---|---|---|---|
| 4a | Domingo 04:00 UTC | Domingo 04:00 | Sábado 23:00 — fin de semana, después 22:00 | 409 Conflict |
| 4b | Domingo 14:00 UTC | Domingo 14:00 | Domingo 09:00 — fin de semana, antes 22:00 | 201 Created |

#### Lógica de zona horaria Bogotá

El handler convierte el `startDate` UTC a `America/Bogota` (UTC-5). RN-03 se activa cuando:
- `DayOfWeek` es Sábado o Domingo **Y**
- `TimeOfDay > 21:59:59` (es decir, ≥ 22:00)

Domingo 04:00 UTC → Sábado 23:00 Bogotá → dispara RN-03 ✅
Domingo 14:00 UTC → Domingo 09:00 Bogotá → seguro ✅

---

### 5. `TicketLimit_24hRule_Overrides_PriceRule`

| Atributo | Valor |
|---|---|
| **Archivo** | `tests/EventosVivos.Tests/RfTests.cs` |
| **Tipo** | Integración — verificación de prioridad entre reglas |
| **RFs cubiertos** | RF-03 |
| **RNs cubiertas** | RN-05 (precio >$100 → máx 10) + regla de prioridad RF-03 (<24h → máx 5) |

#### Escenarios

| # | Escenario | Condiciones | Cantidad | Status esperado |
|---|---|---|---|---|
| 5a | Urgente + caro | Inicia en 12h (<24h), precio $150 (>$100) | 7 entradas | 409 Conflict — bloqueado por regla de 24h (máx 5), **no** por regla de precio (máx 10) |
| 5b | No urgente + caro | Inicia en 10 días, precio $200 (>$100) | 7 entradas | 201 Created — regla de precio permite hasta 10 |

#### Lógica de prioridad (según RF-03)

La regla de 24 horas (máx 5 entradas) tiene **prioridad más alta** que la regla de precio (máx 10 entradas). Si un evento es urgente Y caro, aplica el límite más estricto de 24 horas. Este test confirma:
- Escenario 5a: 7 > 5 (regla 24h) → rechazado ✅
- Escenario 5b: 7 < 10 (regla precio) → aceptado ✅

---

## Ejecutar las Pruebas

```bash
# Desde la raíz del proyecto
dotnet test tests/EventosVivos.Tests
```

Las pruebas usan una **base de datos InMemory** (no requieren PostgreSQL). El `WebApplicationFactory` reemplaza la base de datos real y remueve los servicios background automáticamente.
