---
name: atm-retiro-workflow
description: Guía operativa para mantener, probar y documentar el caso de uso "Retirar Efectivo" en ATMSimulation (Clean Architecture, EF Core SQL Server, Swagger y pruebas xUnit).
---

# Skill: Flujo de Trabajo ATM Retiro de Efectivo

Usa esta skill cuando trabajes en el proyecto `ATMSimulation.slnx` para implementar cambios, verificar la UI dividida, actualizar la documentación OpenAPI o ejecutar la suite de pruebas.

## Estructura de Capas
- `ATMSimulation.Domain`: Entidades (`Cuenta`, `Transaccion`, `Recibo`), excepciones de dominio, `ICalculadoraComision` y `ReglasRetiro`.
- `ATMSimulation.Application`: DTOs, contratos (`IRetiroEfectivoService`, `ICuentaRepository`, `ITransaccionRepository`, `IUnitOfWork`) y casos de uso (`CalculadorComisionService`, `RetiroEfectivoService`).
- `ATMSimulation.Infraestructure`: `AtmDbContext`, configuraciones Fluent API, migraciones, `UnitOfWork`, repositorios y `AtmDbSeeder`.
- `ATMSimulation.Web`: `RetiroController` (`/Retiro` y API JSON), vistas divididas (`Views/Retiro/`), `wwwroot/js/retiro-ui.js` y Swagger (`/swagger`).

## Checklist de Verificación
1. **Compilación y XML Docs:**
   ```powershell
   dotnet restore ATMSimulation.slnx
   dotnet build ATMSimulation.slnx --no-restore -v:minimal
   ```
2. **Pruebas Unitarias (26 casos):**
   ```powershell
   dotnet test ATMSimulation.UnitTests/ATMSimulation.UnitTests.csproj --no-restore
   ```
3. **Pruebas de Integración SQL Server (3 casos):**
   ```powershell
   dotnet test ATMSimulation.IntegrationTests/ATMSimulation.IntegrationTests.csproj --no-restore
   ```
4. **Verificación de Ejecución Web y Swagger:**
   - Ejecutar `ATMSimulation.Web` y abrir `/Retiro` para validar la pantalla dividida (selector de montos → vista previa → recibo con últimos 4 dígitos).
   - Abrir `/swagger` para verificar el contrato OpenAPI de `GET /Retiro/VistaPrevia` y `POST /Retiro/Confirmar`.
