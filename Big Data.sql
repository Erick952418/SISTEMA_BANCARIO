
--Índices para Big Data

---Esta parte no estaba en tu documento y ayuda mucho cuando tengas miles o millones de movimientos.
CREATE INDEX IX_Movimientos_Fecha
ON Movimientos(FechaMovimiento);

CREATE INDEX IX_Movimientos_Cuenta
ON Movimientos(IdCuenta);

CREATE INDEX IX_Cuentas_Cliente
ON Cuentas(IdCliente);

CREATE INDEX IX_Prestamos_Cliente
ON Prestamos(IdCliente);

CREATE INDEX IX_Tarjetas_Cliente
ON Tarjetas(IdCliente);


---2. Generación Masiva de Datos

DECLARE @I BIGINT = 1;

WHILE @I <= 100000
BEGIN

    INSERT INTO Movimientos
    (
        FechaMovimiento,
        TipoMovimiento,
        Monto,
        Descripcion,
        IdCuenta
    )
    VALUES
    (
        DATEADD(MINUTE,-@I,GETDATE()),
        'TRANSFERENCIA',
        RAND()*100000,
        'Movimiento Big Data',
        ABS(CHECKSUM(NEWID()))%4+1
    );

    SET @I = @I + 1;

END
GO
---3. Versión Final para la Entrega Cuando todo funcione:

DECLARE @I BIGINT = 1;

WHILE @I <= 1000000
BEGIN

    INSERT INTO Movimientos
    (
        FechaMovimiento,
        TipoMovimiento,
        Monto,
        Descripcion,
        IdCuenta
    )
    VALUES
    (
        DATEADD(MINUTE,-@I,GETDATE()),
        'TRANSFERENCIA',
        RAND()*100000,
        'Movimiento Big Data',
        ABS(CHECKSUM(NEWID()))%4+1
    );

    SET @I = @I + 1;

END
GO
--------4. Verificar Cantidad de Registros
SELECT COUNT(*) AS TotalMovimientos
FROM Movimientos;

---------5. Verificar Movimientos por Cuenta
SELECT
    IdCuenta,
    COUNT(*) AS TotalMovimientos
FROM Movimientos
GROUP BY IdCuenta
ORDER BY TotalMovimientos DESC;
----6. Total de Dinero Movido
SELECT
    SUM(Monto) AS TotalDineroMovido
FROM Movimientos;
----7. Promedio de los Movimientos
SELECT
    AVG(Monto) AS PromedioMovimiento
FROM Movimientos;
---8. Movimiento Máximo
SELECT
    MAX(Monto) AS MovimientoMayor
FROM Movimientos;
-----9. Movimiento Mínimo
SELECT
    MIN(Monto) AS MovimientoMenor
FROM Movimientos;
----10. Distribución de Movimientos
SELECT
    TipoMovimiento,
    COUNT(*) AS Cantidad
FROM Movimientos
GROUP BY TipoMovimiento;
-----11. Minería de Datos - Detección de Posible Fraude Esta consulta corrige el error que aparece en el documento, donde se usa una columna llamada Fecha que no existe. Debe usarse FechaMovimiento.

SELECT
    IdCuenta,
    COUNT(*) AS CantidadMovimientos,
    SUM(Monto) AS TotalMovido
FROM Movimientos
WHERE FechaMovimiento >= DATEADD(HOUR,-24,GETDATE())
GROUP BY IdCuenta
HAVING
    COUNT(*) > 500
    OR
    SUM(Monto) > 1000000;
 ----12. Consulta Analítica Extra (Recomendada) Cuentas con más actividad:

SELECT TOP 10
    IdCuenta,
    COUNT(*) AS TotalMovimientos
FROM Movimientos
GROUP BY IdCuenta
ORDER BY TotalMovimientos DESC;