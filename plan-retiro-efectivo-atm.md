# Plan de Desarrollo: Caso de Uso "Retirar Efectivo" (ATM)

**Stack tecnológico:** C#, ASP.NET Core, SQL Server 2025  
**Principio rector:** Arquitectura Limpia (lógica de cálculo de comisiones y validación de saldo desacoplada de la interfaz gráfica).

---

## 1. Arquitectura y Estructura de Archivos

Se propone una **Arquitectura Limpia (Clean Architecture)** organizada en 4 proyectos principales dentro de la solución, garantizando que las reglas de comisiones y validación de fondos no dependan de la UI ni de la base de datos:

```text
AtmSimulation.sln
├── src/
│   ├── AtmSimulation.Domain/                 # Núcleo: Entidades, Value Objects, Reglas puras e Interfaces base
│   │   ├── Entities/
│   │   │   ├── Cuenta.cs
│   │   │   ├── Transaccion.cs
│   │   │   └── Recibo.cs
│   │   ├── Exceptions/
│   │   │   ├── FondosInsuficientesException.cs
│   │   │   └── MontoInvalidoException.cs
│   │   └── Services/
│   │       └── ICalculadoraComision.cs       # Contrato puro para cálculo de comisiones
│   │
│   ├── AtmSimulation.Application/            # Casos de uso, DTOs y Contratos de repositorios
│   │   ├── DTOs/
│   │   │   ├── MontoDisponibleDto.cs
│   │   │   ├── VistaPreviaRetiroDto.cs
│   │   │   ├── SolicitudRetiroDto.cs
│   │   │   └── ReciboRetiroDto.cs
│   │   ├── Interfaces/
│   │   │   ├── ICuentaRepository.cs
│   │   │   ├── ITransaccionRepository.cs
│   │   │   ├── IUnitOfWork.cs
│   │   │   └── IRetiroEfectivoService.cs
│   │   └── UseCases/
│   │       ├── CalculadorComisionService.cs  # Regla de comisiones desacoplada
│   │       └── RetiroEfectivoService.cs      # Orquestación de vista previa y retiro
│   │
│   ├── AtmSimulation.Infrastructure/         # Persistencia en SQL Server 2025 (EF Core / Dapper)
│   │   ├── Persistence/
│   │   │   ├── AtmDbContext.cs
│   │   │   ├── Configurations/
│   │   │   │   ├── CuentaConfiguration.cs
│   │   │   │   └── TransaccionConfiguration.cs
│   │   │   └── UnitOfWork.cs
│   │   └── Repositories/
│   │       ├── CuentaRepository.cs
│   │       └── TransaccionRepository.cs
│   │
│   └── AtmSimulation.Web/                    # ASP.NET Core (MVC / Razor Pages + API endpoints)
│       ├── Controllers/
│       │   └── RetiroController.cs           # Sirve la vista y expone endpoints JSON/PartialView
│       ├── ViewModels/
│       │   └── RetiroPantallaViewModel.cs
│       ├── Views/
│       │   └── Retiro/
│       │       ├── Index.cshtml              # Contenedor de pantalla dividida (Izquierda/Derecha)
│       │       ├── _PanelMontos.cshtml       # Panel izquierdo: botones en múltiplos de $200.00
│       │       ├── _VistaPreviaCuenta.cshtml # Panel derecho (Estado 1): preview dinámico
│       │       └── _ReciboRetiro.cshtml      # Panel derecho (Estado 2): comprobante final
│       └── wwwroot/
│           └── js/
│               └── retiro-ui.js              # Eventos de selección y reemplazo dinámico del panel derecho
│
└── tests/
    ├── AtmSimulation.UnitTests/              # Pruebas de dominio, comisiones y validaciones
    └── AtmSimulation.IntegrationTests/       # Pruebas de concurrencia y persistencia en SQL Server 2025
```

**Flujo de dependencias:** `Web` → `Application` → `Domain` ← `Infrastructure` (la UI y la BD apuntan hacia el núcleo, nunca al revés).

---

## 2. Definición de Estructuras de Datos y Contratos

### A. Estructuras de Datos (Entidades y Persistencia en SQL Server 2025)

1. **`Cuenta`** (Tabla `Cuentas`):
   - `Id` (`Guid` / `UNIQUEIDENTIFIER`, PK): Identificador único de la cuenta.
   - `NumeroCuenta` (`string` / `VARCHAR(20)`, Único): Número completo de cuenta (usado en backend para derivar los últimos 4 dígitos).
   - `NombreTitular` (`string` / `NVARCHAR(120)`): Nombre completo del cliente.
   - `SaldoActual` (`decimal(18,2)` / `DECIMAL(18,2)`): Saldo disponible, con restricción `CHECK (SaldoActual >= 0)`.
   - `Estado` (`enum`: `Activa`, `Bloqueada`, `Inactiva`): Control de disponibilidad operativa.
   - `RowVersion` (`byte[]` / `ROWVERSION`): Token de concurrencia optimista para evitar condiciones de carrera entre retiros simultáneos.

2. **`Transaccion`** (Tabla `Transacciones`):
   - `Id` (`Guid` / `UNIQUEIDENTIFIER`, PK): Identificador único de la operación.
   - `CuentaId` (`Guid` / `UNIQUEIDENTIFIER`, FK → `Cuentas.Id`): Cuenta afectada.
   - `Tipo` (`enum`: `Retiro`): Tipo de movimiento.
   - `MontoRetirado` (`decimal(18,2)`): Monto solicitado en efectivo (múltiplo de `$200.00`).
   - `ComisionCobrada` (`decimal(18,2)`): Comisión calculada al momento de la operación.
   - `MontoTotalDebitado` (`decimal(18,2)`): Suma exacta de `MontoRetirado + ComisionCobrada`.
   - `SaldoAnterior` (`decimal(18,2)`): Instantánea del saldo previo.
   - `SaldoPosterior` (`decimal(18,2)`): Instantánea del saldo resultante.
   - `FechaUtc` (`DateTime` / `DATETIME2`): Marca de tiempo de la transacción.
   - `ClaveIdempotencia` (`Guid` / `UNIQUEIDENTIFIER`, Único): Evita cobros duplicados por doble clic o reintentos de red.

3. **`Recibo`** (Modelo de salida / Proyección de `Transaccion` + `Cuenta`):
   - `FolioTransaccion` (`Guid` o código corto legible): Referencia del movimiento.
   - `UltimosCuatroDigitos` (`string`): Últimos 4 caracteres de `Cuenta.NumeroCuenta` (enmascarado, nunca el número completo).
   - `NombreCliente` (`string`): `Cuenta.NombreTitular`.
   - `CantidadRetirada` (`decimal(18,2)`): Efectivo entregado.
   - `CobroPorComision` (`decimal(18,2)`): Comisión aplicada.
   - `FechaHoraOperacion` (`DateTime`): Timestamp del comprobante.

### B. Contratos / Interfaces Principales (Sin implementación)

- **`ICalculadoraComision`** (en `Domain`):
  - `decimal Calcular(decimal montoRetiro)` — Recibe el monto y retorna la comisión según la regla vigente (tarifa fija, porcentaje o escalonada), totalmente aislada de la UI y la BD.
- **`IRetiroEfectivoService`** (en `Application`):
  - `IReadOnlyList<decimal> ObtenerMontosPermitidos()` — Genera/devuelve los montos estrictamente en múltiplos de `$200.00`.
  - `Task<VistaPreviaRetiroDto> CalcularVistaPreviaAsync(Guid cuentaId, decimal montoSeleccionado)` — Valida el múltiplo, consulta el saldo actual, invoca `ICalculadoraComision`, calcula `SaldoFinalProyectado` e indica si alcanza el saldo.
  - `Task<ReciboRetiroDto> EjecutarRetiroAsync(SolicitudRetiroDto solicitud)` — Valida reglas de negocio y fondos (`monto + comision <= saldo`), ejecuta el débito atómico en BD y retorna el `ReciboRetiroDto`.
- **`ICuentaRepository` / `IUnitOfWork`** (en `Application`):
  - `Task<Cuenta?> ObtenerPorIdAsync(Guid cuentaId)`
  - `Task ActualizarSaldoConcurrenciaAsync(Cuenta cuenta)`
  - `Task BeginTransactionAsync()` / `CommitAsync()` / `RollbackAsync()`

---

## 3. Reglas de Negocio y Diseño de la Interfaz Dividida

### Reglas de Negocio Clave
1. **Regla de denominación:** Todo monto seleccionado o enviado al backend debe cumplir `monto > 0` y `monto % 200m == 0`. El backend nunca confía en el monto enviado por el cliente sin revalidar esta regla.
2. **Cálculo de comisión:** Se ejecuta exclusivamente en `ICalculadoraComision`. La vista previa y el retiro definitivo consumen exactamente el mismo servicio para garantizar coherencia entre lo proyectado y lo cobrado.
3. **Validación de fondos suficientes:** La condición obligatoria es `Cuenta.SaldoActual >= (MontoRetiro + Comision)`. Si el saldo cubre el monto pero no la comisión, la operación debe rechazarse con un mensaje claro.
4. **Atomicidad e idempotencia:** El débito a `Cuenta` y la inserción en `Transacciones` ocurren dentro de una única transacción ACID en SQL Server 2025 (`Serializable` o control optimista con `RowVersion`).

### Diseño de la Interfaz Dividida (Layout 50/50 o 40/60)
- **Panel Izquierdo (Selector de Montos):**
  - Lista de botones/tarjetas con montos fijos en múltiplos de `$200.00` (ej. `$200.00`, `$400.00`, `$600.00`, `$800.00`, `$1,000.00`, `$2,000.00`, etc.).
  - Mantiene estado visual activo sobre el monto seleccionado y se bloquea tras confirmar un retiro exitoso para evitar operaciones accidentales.
- **Panel Derecho (Contenedor Dinámico con 2 Estados):**
  - **Estado 0 (Inicial):** Mensaje solicitando seleccionar un monto del panel izquierdo.
  - **Estado 1 (Vista Previa del Estado de Cuenta):** Se actualiza dinámicamente (vía `fetch` a un endpoint de vista previa en ASP.NET Core que devuelve JSON o una Partial View) cada vez que se hace clic en un monto. Muestra:
    - Nombre del titular
    - Saldo actual
    - Cantidad a retirar
    - Comisión aplicada
    - Saldo final proyectado (`SaldoActual - Cantidad - Comisión`)
    - Botón **"Retirar efectivo"** (habilitado únicamente si `SaldoFinalProyectado >= 0`, o mostrando alerta visual si no hay fondos suficientes).
  - **Estado 2 (Recibo de Retiro):** Al presionar "Retirar efectivo" y recibir respuesta exitosa del servidor, el contenido del panel derecho se **reemplaza completamente** por el componente de recibo mostrando:
    - Últimos 4 dígitos de la cuenta (ej. `**** 4821`)
    - Nombre del cliente
    - Cantidad retirada
    - Cobro por comisión

---

## 4. Plan de Desarrollo Incremental por Fases

### Fase 1: Dominio y Reglas de Negocio (Backend Core)
1. Crear la solución y los proyectos `Domain` y `Application`.
2. Definir las entidades `Cuenta`, `Transaccion`, el modelo `Recibo` y las excepciones de dominio.
3. Definir `ICalculadoraComision` e implementar `CalculadorComisionService` con la política de comisiones requerida.
4. Definir las invariantes de validación: múltiplo de `$200.00` y suficiencia de fondos considerando `monto + comisión`.

### Fase 2: Persistencia e Infraestructura (SQL Server 2025)
1. Configurar `AtmDbContext` y las configuraciones Fluent API (`DECIMAL(18,2)` para montos, restricción `CHECK` de saldo no negativo, índice único en `ClaveIdempotencia` y `RowVersion` para concurrencia).
2. Generar migraciones iniciales y script de datos semilla (cuentas de prueba con distintos saldos).
3. Implementar `CuentaRepository`, `TransaccionRepository` y `UnitOfWork` con soporte de transacciones explícitas.

### Fase 3: Capa de Aplicación y Contratos Web (API / Endpoints)
1. Implementar `RetiroEfectivoService` con los métodos de vista previa y ejecución de retiro.
2. En `RetiroController`, exponer:
   - `GET /Retiro`: Carga la pantalla dividida inicial con la lista de montos permitidos.
   - `GET /Retiro/VistaPrevia?monto={monto}`: Retorna `VistaPreviaRetiroDto` (o Partial View `_VistaPreviaCuenta`).
   - `POST /Retiro/Confirmar`: Recibe `SolicitudRetiroDto` (incluyendo `ClaveIdempotencia`), ejecuta el retiro y retorna `ReciboRetiroDto` (o Partial View `_ReciboRetiro`) o un código `400/409` en caso de error de negocio.

### Fase 4: Frontend / Interfaz Dividida (UI)
1. Maquetar `Index.cshtml` con diseño de dos columnas responsivas (Panel Izquierdo y Panel Derecho).
2. Implementar `_PanelMontos.cshtml` renderizando únicamente la lista generada por el backend.
3. Implementar `retiro-ui.js`:
   - Al hacer clic en un monto: solicitar la vista previa al servidor, renderizar el panel derecho con los datos proyectados y generar un `ClaveIdempotencia` (UUID) para la intención de retiro.
   - Al hacer clic en **"Retirar efectivo"**: deshabilitar el botón mientras procesa (prevenir doble envío), enviar `POST /Retiro/Confirmar` y, si es exitoso, reemplazar el DOM del panel derecho con `_ReciboRetiro.cshtml`.

### Fase 5: Estrategia de Pruebas
1. **Pruebas Unitarias (`UnitTests`):**
   - Probar `CalculadorComisionService` con distintos montos válidos e inválidos.
   - Probar `RetiroEfectivoService` usando mocks de repositorios para validar vista previa, rechazo por monto no múltiplo de `$200.00` y rechazo cuando `Saldo < Monto + Comisión`.
2. **Pruebas de Integración (`IntegrationTests`):**
   - Ejecutar contra una instancia real de SQL Server 2025 (o contenedor) verificando que, ante un error en la inserción de `Transaccion`, el saldo de `Cuenta` no se modifique (rollback).
   - Probar concurrencia optimista (`RowVersion`) enviando dos retiros simultáneos sobre la misma cuenta.
   - Verificar idempotencia enviando dos veces la misma `ClaveIdempotencia`.
3. **Pruebas Funcionales / UI (E2E):**
   - Verificar flujo completo: selección de monto → actualización dinámica del panel derecho → clic en "Retirar efectivo" → reemplazo por el recibo con los 4 últimos dígitos correctos.

---

## 5. Casos Borde (Edge Cases) Críticos a Validar

1. **Saldo cubre el monto pero NO la comisión:** Ej. Saldo de `$1,000.00`, retiro de `$1,000.00` con comisión de `$30.00` (total `$1,030.00`). Debe rechazarse tanto en la vista previa (deshabilitando confirmación o advirtiendo) como de forma estricta en el backend.
2. **Saldo exacto al total (monto + comisión):** Ej. Saldo de `$1,030.00`, retiro de `$1,000.00` + `$30.00` de comisión. Debe permitirse y dejar `SaldoActual = 0.00`.
3. **Manipulación de parámetros desde el cliente:** Envío manual de un monto no múltiplo de `$200.00` (ej. `$150.00`, `$200.50`, `0` o `-200`) al endpoint `POST /Retiro/Confirmar`. El backend debe rechazarlo antes de consultar o debitar.
4. **Doble clic o reintento de red ("Retirar efectivo"):** El usuario presiona el botón dos veces rápido. El botón debe deshabilitarse en UI y el backend debe validar `ClaveIdempotencia` para no debitar dos veces.
5. **Condición de carrera (Concurrencia):** Dos sesiones/peticiones intentan retirar simultáneamente de la misma cuenta cuando el saldo solo alcanza para una operación. `RowVersion` en SQL Server 2025 debe abortar la segunda transacción.
6. **Cambio de monto antes de confirmar:** El usuario selecciona `$400.00`, ve la vista previa, luego selecciona `$800.00` y presiona "Retirar efectivo". Debe garantizarse que el monto confirmado corresponda al último seleccionado y se regenere la `ClaveIdempotencia`.
7. **Precisión decimal y redondeo:** Uso estricto de `decimal(18,2)` en C# y SQL Server para evitar errores de punto flotante en sumas y restas de comisiones.
8. **Enmascaramiento y longitud de cuenta:** Cuentas con menos de 4 dígitos (caso defensivo) o manejo seguro para extraer exactamente los últimos 4 caracteres sin exponer el número completo en el recibo ni en respuestas JSON.
9. **Cuenta inactiva o bloqueada:** Si la cuenta cambia a estado `Bloqueada` entre la carga de la pantalla y el clic en confirmar, la transacción debe ser rechazada.
