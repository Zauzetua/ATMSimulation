-- Script de datos semilla para SQL Server 2025 (idempotente)
IF NOT EXISTS (SELECT 1 FROM dbo.Cuentas WHERE Id = '11111111-1111-1111-1111-111111111111')
BEGIN
    INSERT INTO dbo.Cuentas (Id, NumeroCuenta, NombreTitular, SaldoActual, Estado)
    VALUES ('11111111-1111-1111-1111-111111111111', '4532987612344821', N'Carlos Mendoza Rivera', 5000.00, 'Activa');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Cuentas WHERE Id = '22222222-2222-2222-2222-222222222222')
BEGIN
    INSERT INTO dbo.Cuentas (Id, NumeroCuenta, NombreTitular, SaldoActual, Estado)
    VALUES ('22222222-2222-2222-2222-222222222222', '4532987612347710', N'Ana Sofía López', 1000.00, 'Activa');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Cuentas WHERE Id = '33333333-3333-3333-3333-333333333333')
BEGIN
    INSERT INTO dbo.Cuentas (Id, NumeroCuenta, NombreTitular, SaldoActual, Estado)
    VALUES ('33333333-3333-3333-3333-333333333333', '4532987612349035', N'Luis Fernando Torres', 1030.00, 'Activa');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Cuentas WHERE Id = '44444444-4444-4444-4444-444444444444')
BEGIN
    INSERT INTO dbo.Cuentas (Id, NumeroCuenta, NombreTitular, SaldoActual, Estado)
    VALUES ('44444444-4444-4444-4444-444444444444', '4532987612340099', N'María Elena Gómez', 1500.00, 'Bloqueada');
END
GO
