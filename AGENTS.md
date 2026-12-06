# Reglas del Proyecto: ATMSimulation

Este archivo define las reglas operativas y arquitectónicas que deben respetar los agentes de IA y desarrolladores al trabajar en `ATMSimulation.slnx`.

## 1. Arquitectura Limpia (Clean Architecture)
- Respetar estrictamente el flujo de dependencias: `Web -> Application -> Domain <- Infraestructure`.
- `ATMSimulation.Domain` no debe referenciar paquetes de EF Core, ASP.NET Core ni infraestructura externa.
- Toda lógica de cálculo de comisiones (`ICalculadoraComision`) y validación de saldo debe permanecer desacoplada de la UI y de los controladores.

## 2. Reglas de Negocio del Caso de Uso "Retirar Efectivo"
- **Denominación obligatoria:** Todo monto de retiro debe ser positivo y múltiplo exacto de `$200.00` (`ReglasRetiro.ValidarMonto`). El backend nunca debe confiar en el monto enviado por el cliente sin revalidarlo.
- **Suficiencia de fondos:** Se debe validar siempre `SaldoActual >= MontoRetiro + Comision`. Si el saldo cubre el monto pero no la comisión, la operación debe rechazarse.
- **Precisión monetaria:** Usar `decimal` en C# y `DECIMAL(18,2)` en SQL Server para todos los importes.
- **Idempotencia y concurrencia:** Todo retiro definitivo requiere `ClaveIdempotencia` única y control de concurrencia optimista mediante `RowVersion`.
- **Privacidad en comprobantes:** Enmascarar el número de cuenta mostrando únicamente los últimos 4 dígitos (`ObtenerUltimosCuatroDigitos()`).

## 3. Estándares de Documentación y Pruebas
- Documentar contratos, DTOs y endpoints públicos con comentarios XML (`/// <summary>`, `<param>`, `<returns>`).
- Mantener actualizada la especificación OpenAPI/Swagger en `ATMSimulation.Web` (`/swagger`).
- Todo cambio en reglas de dominio o casos de uso debe verificarse con `ATMSimulation.UnitTests` y `ATMSimulation.IntegrationTests`.

## 4. Flujo de Trabajo Git
- Desarrollar nuevas funcionalidades e integraciones en la rama `Develop`.
- Integrar cambios hacia la rama principal (`master`) únicamente mediante Pull Request tras verificar compilación y pruebas.
