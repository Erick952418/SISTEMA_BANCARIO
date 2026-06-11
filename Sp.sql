-- =========================================================================
-- PROCEDIMIENTOS ALMACENADOS DEL SISTEMA BANCARIO
-- =========================================================================

-- 1. SP_CrearCliente
CREATE PROCEDURE SP_CrearCliente
(
    @Cedula VARCHAR(20),
    @Nombre VARCHAR(100),
    @Apellido VARCHAR(100),
    @Telefono VARCHAR(20)
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        INSERT INTO Clientes (Cedula, Nombre, Apellido, Telefono)
        VALUES (@Cedula, @Nombre, @Apellido, @Telefono);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 2. SP_CrearCuenta
CREATE PROCEDURE SP_CrearCuenta
(
    @NumeroCuenta VARCHAR(20),
    @TipoCuenta VARCHAR(50),
    @IdCliente INT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        -- Validar que el cliente exista
        IF NOT EXISTS (SELECT 1 FROM Clientes WHERE IdCliente = @IdCliente)
        BEGIN
            RAISERROR('El cliente especificado no existe.', 16, 1);
            RETURN;
        END

        INSERT INTO Cuentas (NumeroCuenta, TipoCuenta, Saldo, Estado, IdCliente)
        VALUES (@NumeroCuenta, @TipoCuenta, 0.00, 'Activa', @IdCliente);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 3. SP_CrearTarjeta
CREATE PROCEDURE SP_CrearTarjeta
(
    @NumeroTarjeta VARCHAR(30),
    @TipoTarjeta VARCHAR(30),
    @LimiteCredito DECIMAL(18,2),
    @IdCliente INT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Clientes WHERE IdCliente = @IdCliente)
        BEGIN
            RAISERROR('El cliente especificado no existe.', 16, 1);
            RETURN;
        END

        INSERT INTO Tarjetas (NumeroTarjeta, TipoTarjeta, LimiteCredito, SaldoUtilizado, Estado, IdCliente)
        VALUES (@NumeroTarjeta, @TipoTarjeta, @LimiteCredito, 0.00, 'Activa', @IdCliente);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 4. SP_CrearPrestamo
CREATE PROCEDURE SP_CrearPrestamo
(
    @Monto DECIMAL(18,2),
    @TasaInteres DECIMAL(5,2),
    @PlazoMeses INT,
    @CuotaMensual DECIMAL(18,2),
    @IdCliente INT
)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Clientes WHERE IdCliente = @IdCliente)
        BEGIN
            RAISERROR('El cliente especificado no existe.', 16, 1);
            RETURN;
        END

        INSERT INTO Prestamos (Monto, TasaInteres, PlazoMeses, CuotaMensual, Estado, FechaPrestamo, IdCliente)
        VALUES (@Monto, @TasaInteres, @PlazoMeses, @CuotaMensual, 'Activo', GETDATE(), @IdCliente);
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 5. SP_Deposito
CREATE PROCEDURE SP_Deposito
(
    @IdCuenta INT,
    @Monto DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @Monto <= 0
    BEGIN
        RAISERROR('El monto del depósito debe ser mayor a cero.', 16, 1);
        RETURN;
    END

    IF NOT EXISTS (SELECT 1 FROM Cuentas WHERE IdCuenta = @IdCuenta AND Estado = 'Activa')
    BEGIN
        RAISERROR('La cuenta no existe o no está activa.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Cuentas
        SET Saldo = Saldo + @Monto
        WHERE IdCuenta = @IdCuenta;

        INSERT INTO Movimientos (FechaMovimiento, TipoMovimiento, Monto, Descripcion, IdCuenta)
        VALUES (GETDATE(), 'DEPOSITO', @Monto, 'Depósito realizado en ventanilla/cajero', @IdCuenta);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 6. SP_Retiro
CREATE PROCEDURE SP_Retiro
(
    @IdCuenta INT,
    @Monto DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SaldoActual DECIMAL(18,2);
    DECLARE @EstadoCuenta VARCHAR(20);

    SELECT @SaldoActual = Saldo, @EstadoCuenta = Estado
    FROM Cuentas
    WHERE IdCuenta = @IdCuenta;

    IF @SaldoActual IS NULL
    BEGIN
        RAISERROR('La cuenta especificada no existe.', 16, 1);
        RETURN;
    END

    IF @EstadoCuenta != 'Activa'
    BEGIN
        RAISERROR('La cuenta está inactiva o bloqueada.', 16, 1);
        RETURN;
    END

    IF @Monto <= 0
    BEGIN
        RAISERROR('El monto del retiro debe ser mayor a cero.', 16, 1);
        RETURN;
    END

    IF @SaldoActual < @Monto
    BEGIN
        RAISERROR('Saldo insuficiente para realizar el retiro.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Cuentas
        SET Saldo = Saldo - @Monto
        WHERE IdCuenta = @IdCuenta;

        INSERT INTO Movimientos (FechaMovimiento, TipoMovimiento, Monto, Descripcion, IdCuenta)
        VALUES (GETDATE(), 'RETIRO', @Monto, 'Retiro realizado en ventanilla/cajero', @IdCuenta);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 7. SP_Transferencia
CREATE PROCEDURE SP_Transferencia
(
    @CuentaOrigen INT,
    @CuentaDestino INT,
    @Monto DECIMAL(18,2)
)
AS
BEGIN
    SET NOCOUNT ON;

    IF @CuentaOrigen = @CuentaDestino
    BEGIN
        RAISERROR('No se puede transferir a la misma cuenta de origen.', 16, 1);
        RETURN;
    END

    DECLARE @SaldoActual DECIMAL(18,2);
    DECLARE @EstadoOrigen VARCHAR(20);
    DECLARE @EstadoDestino VARCHAR(20);

    SELECT @SaldoActual = Saldo, @EstadoOrigen = Estado 
    FROM Cuentas WHERE IdCuenta = @CuentaOrigen;

    SELECT @EstadoDestino = Estado 
    FROM Cuentas WHERE IdCuenta = @CuentaDestino;

    IF @SaldoActual IS NULL OR @EstadoDestino IS NULL
    BEGIN
        RAISERROR('Una o ambas cuentas no existen.', 16, 1);
        RETURN;
    END

    IF @EstadoOrigen != 'Activa' OR @EstadoDestino != 'Activa'
    BEGIN
        RAISERROR('Una o ambas cuentas no están activas.', 16, 1);
        RETURN;
    END

    IF @Monto <= 0
    BEGIN
        RAISERROR('El monto de la transferencia debe ser mayor a cero.', 16, 1);
        RETURN;
    END

    IF @SaldoActual < @Monto
    BEGIN
        RAISERROR('Saldo insuficiente en la cuenta de origen.', 16, 1);
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE Cuentas SET Saldo = Saldo - @Monto WHERE IdCuenta = @CuentaOrigen;
        UPDATE Cuentas SET Saldo = Saldo + @Monto WHERE IdCuenta = @CuentaDestino;

        INSERT INTO Movimientos (FechaMovimiento, TipoMovimiento, Monto, Descripcion, IdCuenta)
        VALUES (GETDATE(), 'TRANSFERENCIA_ENVIADA', @Monto, 'Transferencia enviada a cuenta ' + CAST(@CuentaDestino AS VARCHAR(20)), @CuentaOrigen);

        INSERT INTO Movimientos (FechaMovimiento, TipoMovimiento, Monto, Descripcion, IdCuenta)
        VALUES (GETDATE(), 'TRANSFERENCIA_RECIBIDA', @Monto, 'Transferencia recibida de cuenta ' + CAST(@CuentaOrigen AS VARCHAR(20)), @CuentaDestino);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

-- 8. SP_ConsultarSaldo
CREATE PROCEDURE SP_ConsultarSaldo
(
    @IdCuenta INT
)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT NumeroCuenta, Saldo, Estado
    FROM Cuentas
    WHERE IdCuenta = @IdCuenta;
END
GO

-- 9. SP_ListarMovimientosCuenta
CREATE PROCEDURE SP_ListarMovimientosCuenta
(
    @IdCuenta INT
)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Se especifican las columnas en lugar de usar SELECT * para mejor rendimiento
    SELECT IdMovimiento, FechaMovimiento, TipoMovimiento, Monto, Descripcion
    FROM Movimientos
    WHERE IdCuenta = @IdCuenta
    ORDER BY FechaMovimiento DESC;
END
GO

-- 10. SP_DesactivarCuenta
CREATE PROCEDURE SP_DesactivarCuenta
(
    @IdCuenta INT
)
AS
BEGIN
    SET NOCOUNT ON;
    
    BEGIN TRY
        IF NOT EXISTS (SELECT 1 FROM Cuentas WHERE IdCuenta = @IdCuenta)
        BEGIN
            RAISERROR('La cuenta especificada no existe.', 16, 1);
            RETURN;
        END

        UPDATE Cuentas
        SET Estado = 'Inactiva'
        WHERE IdCuenta = @IdCuenta;
    END TRY
    BEGIN CATCH
        DECLARE @ErrorMsg NVARCHAR(4000) = ERROR_MESSAGE();
        RAISERROR(@ErrorMsg, 16, 1);
    END CATCH
END
GO

----------------------------------------------------------------------------------------------------------------------------------------

USE BANCO_BIGDATA;
GO

PRINT '===================================================';
PRINT '1. CREACIÓN DE CLIENTES NICARAGÜENSES';
PRINT '===================================================';
-- Formato Cédula: DDD-DDMMYY-XXXXL (Departamento-Fecha-Consecutivo-Letra)
-- Teléfonos: 8 dígitos iniciando con 7 u 8 (Móviles de Nicaragua)

EXEC SP_CrearCliente @Cedula = '001-150885-0001A', @Nombre = 'Carlos Alberto', @Apellido = 'Blandón López', @Telefono = '88881234'; -- Managua
EXEC SP_CrearCliente @Cedula = '002-120490-0002B', @Nombre = 'María José', @Apellido = 'Chamorro Urbina', @Telefono = '77775678'; -- León
EXEC SP_CrearCliente @Cedula = '006-050792-0003C', @Nombre = 'Luis Fernando', @Apellido = 'Sandoval García', @Telefono = '86669012'; -- Chinandega
GO

PRINT '===================================================';
PRINT '2. CREACIÓN DE CUENTAS BANCARIAS';
PRINT '===================================================';
-- Carlos Blandón tendrá dos cuentas (Córdobas y Dólares)
EXEC SP_CrearCuenta @NumeroCuenta = '100-001-000001', @TipoCuenta = 'Ahorro en Córdobas', @IdCliente = 1;
EXEC SP_CrearCuenta @NumeroCuenta = '200-001-000002', @TipoCuenta = 'Ahorro en Dólares', @IdCliente = 1;

-- María Chamorro tendrá una cuenta
EXEC SP_CrearCuenta @NumeroCuenta = '100-002-000003', @TipoCuenta = 'Ahorro en Córdobas', @IdCliente = 2;

-- Luis Sandoval tendrá una cuenta
EXEC SP_CrearCuenta @NumeroCuenta = '100-003-000004', @TipoCuenta = 'Ahorro en Córdobas', @IdCliente = 3;
GO

PRINT '===================================================';
PRINT '3. CREACIÓN DE TARJETAS DE CRÉDITO';
PRINT '===================================================';
EXEC SP_CrearTarjeta @NumeroTarjeta = '4111-1111-1111-1111', @TipoTarjeta = 'Visa Clásica', @LimiteCredito = 50000.00, @IdCliente = 1;
EXEC SP_CrearTarjeta @NumeroTarjeta = '5222-2222-2222-2222', @TipoTarjeta = 'Mastercard Oro', @LimiteCredito = 25000.00, @IdCliente = 2;
GO

PRINT '===================================================';
PRINT '4. CREACIÓN DE PRÉSTAMOS';
PRINT '===================================================';
-- Préstamo personal para Carlos Blandón: C$ 100,000 al 12% anual a 12 meses
EXEC SP_CrearPrestamo @Monto = 100000.00, @TasaInteres = 12.00, @PlazoMeses = 12, @CuotaMensual = 8884.88, @IdCliente = 1;
GO

PRINT '===================================================';
PRINT '5. OPERACIONES BANCARIAS (Depósitos, Retiros, Transferencias)';
PRINT '===================================================';

-- 5.1 Depósitos iniciales
PRINT '--- Depósito de C$ 50,000 a la cuenta de Carlos (Cuenta 1) ---';
EXEC SP_Deposito @IdCuenta = 1, @Monto = 50000.00;

PRINT '--- Depósito de C$ 30,000 a la cuenta de María (Cuenta 3) ---';
EXEC SP_Deposito @IdCuenta = 3, @Monto = 30000.00;

-- 5.2 Retiros
PRINT '--- Retiro de C$ 10,000 de la cuenta de Carlos (Cuenta 1) ---';
EXEC SP_Retiro @IdCuenta = 1, @Monto = 10000.00;

-- 5.3 Transferencias
PRINT '--- Transferencia de C$ 15,000 de Carlos (1) a María (3) ---';
EXEC SP_Transferencia @CuentaOrigen = 1, @CuentaDestino = 3, @Monto = 15000.00;

PRINT '--- Transferencia de C$ 5,000 de María (3) a Luis (4) ---';
EXEC SP_Transferencia @CuentaOrigen = 3, @CuentaDestino = 4, @Monto = 5000.00;
GO

PRINT '===================================================';
PRINT '6. CONSULTAS DE VERIFICACIÓN';
PRINT '===================================================';

PRINT '--- Estado actual de las Cuentas ---';
EXEC SP_ConsultarSaldo @IdCuenta = 1; -- Debería ser: 50000 - 10000 - 15000 = 25000
EXEC SP_ConsultarSaldo @IdCuenta = 3; -- Debería ser: 30000 + 15000 - 5000 = 40000
EXEC SP_ConsultarSaldo @IdCuenta = 4; -- Debería ser: 5000
GO

PRINT '--- Movimientos de la Cuenta de Carlos (IdCuenta = 1) ---';
EXEC SP_ListarMovimientosCuenta @IdCuenta = 1;
GO

PRINT '--- Resumen General de Clientes y Cuentas ---';
SELECT c.Nombre + ' ' + c.Apellido AS Cliente, 
       c.Cedula, 
       cu.NumeroCuenta, 
       cu.TipoCuenta, 
       FORMAT(cu.Saldo, 'N2') AS Saldo, 
       cu.Estado
FROM Clientes c
INNER JOIN Cuentas cu ON c.IdCliente = cu.IdCliente
ORDER BY c.IdCliente;
GO

--------------------------------------------------------------------------------------------
-- PRUEBA A: Intentar retirar más dinero del que se tiene (Saldo insuficiente)
-- La cuenta 1 tiene C$ 25,000. Intentamos retirar C$ 30,000.
EXEC SP_Retiro @IdCuenta = 1, @Monto = 30000.00; 
-- Resultado: Mensaje de error controlado "Saldo insuficiente...". El saldo NO se modifica.

-- PRUEBA B: Intentar transferir a la misma cuenta
EXEC SP_Transferencia @CuentaOrigen = 1, @CuentaDestino = 1, @Monto = 1000.00;
-- Resultado: Mensaje de error "No se puede transferir a la misma cuenta...".

-- PRUEBA C: Intentar depositar un monto negativo o cero
EXEC SP_Deposito @IdCuenta = 1, @Monto = -500.00;
-- Resultado: Mensaje de error "El monto del depósito debe ser mayor a cero".

-- PRUEBA D: Intentar crear una cuenta con una cédula que no existe en el sistema
-- Primero obtenemos un ID inexistente (ej. 99)
EXEC SP_CrearCuenta @NumeroCuenta = '999-999-999999', @TipoCuenta = 'Ahorro en Córdobas', @IdCliente = 99;
-- Resultado: Mensaje de error "El cliente especificado no existe".

-------------------------------------------------------------------------------------------------------
PRINT '--- Desactivando la cuenta de Luis Sandoval (IdCuenta = 4) ---';
EXEC SP_DesactivarCuenta @IdCuenta = 4;

-- Ahora intentamos hacer un retiro de esa cuenta que ya está inactiva
PRINT '--- Intentando retirar de la cuenta desactivada ---';
EXEC SP_Retiro @IdCuenta = 4, @Monto = 1000.00;
-- Resultado: Mensaje de error "La cuenta está inactiva o bloqueada".




-----------------------------------------------------------------------------------------------------------
---trigger
---Trigger 1: Auditoría de Cuentas  Se ejecuta cada vez que una cuenta es modificada.
CREATE TRIGGER TR_Auditoria_Cuentas
ON Cuentas
AFTER UPDATE
AS
BEGIN

    INSERT INTO Auditoria
    (
        UsuarioSistema,
        TablaAfectada,
        Operacion,
        Fecha,
        Registro
    )
    SELECT
        SYSTEM_USER,
        'Cuentas',
        'UPDATE',
        GETDATE(),
        'Cuenta modificada'

END
GO
---Trigger 2: Auditoría de Préstamos   Se ejecuta cada vez que se registra un préstamo.
CREATE TRIGGER TR_Auditoria_Prestamos
ON Prestamos
AFTER INSERT
AS
BEGIN

    INSERT INTO Auditoria
    (
        UsuarioSistema,
        TablaAfectada,
        Operacion,
        Fecha,
        Registro
    )
    SELECT
        SYSTEM_USER,
        'Prestamos',
        'INSERT',
        GETDATE(),
        'Prestamo registrado'

END
GO

----Trigger 3 (Recomendado): Auditoría de Clientes
CREATE TRIGGER TR_Auditoria_Clientes
ON Clientes
AFTER INSERT
AS
BEGIN

    INSERT INTO Auditoria
    (
        UsuarioSistema,
        TablaAfectada,
        Operacion,
        Fecha,
        Registro
    )
    SELECT
        SYSTEM_USER,
        'Clientes',
        'INSERT',
        GETDATE(),
        'Nuevo cliente registrado'

END
GO


--Pruebas
--Crear un cliente
EXEC SP_CrearCliente
'001-010101-0001A',
'Juan',
'Perez',
'88888888';

--Crear una cuenta
EXEC SP_CrearCuenta
'100001',
'AHORRO',
1;
--Depositar
EXEC SP_Deposito
1,
5000;
--Ver auditoría
SELECT *
FROM Auditoria;




