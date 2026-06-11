--------------PARTE VII. CONSULTAS ANALÍTICAS



-------------------1. TOP 10 CLIENTES CON MÁS DINERO
SELECT TOP 10
    C.Nombre,
    C.Apellido,
    SUM(CU.Saldo) AS TotalDinero
FROM Clientes C
INNER JOIN Cuentas CU
    ON C.IdCliente = CU.IdCliente
GROUP BY
    C.Nombre,
    C.Apellido
ORDER BY TotalDinero DESC;
GO

-----------------------2. CLIENTES CON MÁS PRÉSTAMOS
SELECT
    C.Nombre,
    C.Apellido,
    COUNT(*) AS CantidadPrestamos
FROM Clientes C
INNER JOIN Prestamos P
    ON C.IdCliente = P.IdCliente
GROUP BY
    C.Nombre,
    C.Apellido
ORDER BY CantidadPrestamos DESC;
GO

------------------3. MOVIMIENTOS DEL DÍA
SELECT
    COUNT(*) AS TotalMovimientos,
    SUM(Monto) AS TotalDineroMovido
FROM Movimientos
WHERE CAST(FechaMovimiento AS DATE) = CAST(GETDATE() AS DATE);
GO

-----------------------4. TARJETAS CON MAYOR UTILIZACIÓN
SELECT TOP 20
    NumeroTarjeta,
    SaldoUtilizado,
    LimiteCredito,
    (SaldoUtilizado * 100.0 / LimiteCredito) AS PorcentajeUso
FROM Tarjetas
WHERE LimiteCredito > 0
ORDER BY SaldoUtilizado DESC;
GO

---------------------5. CLIENTES CON MÁS CUENTAS
SELECT
    C.Nombre,
    C.Apellido,
    COUNT(CU.IdCuenta) AS TotalCuentas
FROM Clientes C
INNER JOIN Cuentas CU
    ON C.IdCliente = CU.IdCliente
GROUP BY
    C.Nombre,
    C.Apellido
ORDER BY TotalCuentas DESC;
GO

---------------------6. PROMEDIO DE SALDOS
SELECT
    AVG(Saldo) AS PromedioSaldo
FROM Cuentas;
GO

----------------------7. CUENTAS CON MAYOR SALDO
SELECT TOP 10
    NumeroCuenta,
    TipoCuenta,
    Saldo
FROM Cuentas
ORDER BY Saldo DESC;
GO

-----------------------8. MONTO TOTAL PRESTADO
SELECT
    SUM(Monto) AS TotalPrestado
FROM Prestamos;
GO

----------------------------9. PRÉSTAMOS ACTIVOS
SELECT
    COUNT(*) AS PrestamosActivos
FROM Prestamos
WHERE Estado = 'ACTIVO';
GO


-----------------------------10. ACTIVIDAD POR CUENTA
SELECT
    IdCuenta,
    COUNT(*) AS TotalMovimientos,
    SUM(Monto) AS TotalMovido
FROM Movimientos
GROUP BY IdCuenta
ORDER BY TotalMovido DESC;
GO

-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------


---------------------PARTE VIII. CONSULTAS DE AUDITORÍA


--------------------1. USUARIOS CON MÁS MODIFICACIONES
SELECT
    UsuarioSistema,
    COUNT(*) AS TotalOperaciones
FROM Auditoria
GROUP BY UsuarioSistema
ORDER BY TotalOperaciones DESC;
GO

-------------------------2. TABLAS MÁS AFECTADAS
SELECT
    TablaAfectada,
    COUNT(*) AS TotalCambios
FROM Auditoria
GROUP BY TablaAfectada
ORDER BY TotalCambios DESC;
GO

---------------------------------3. OPERACIONES REALIZADAS HOY
SELECT *
FROM Auditoria
WHERE CAST(Fecha AS DATE) = CAST(GETDATE() AS DATE);
GO


-----------------------------------4. OPERACIONES POR TIPO
SELECT
    Operacion,
    COUNT(*) AS Total
FROM Auditoria
GROUP BY Operacion
ORDER BY Total DESC;
GO


---------------------------------------5. HISTORIAL COMPLETO DE AUDITORÍA
SELECT
    IdAuditoria,
    UsuarioSistema,
    TablaAfectada,
    Operacion,
    Fecha,
    Registro
FROM Auditoria
ORDER BY Fecha DESC;
GO

------------------------------------------------6. ACTIVIDAD POR FECHA
SELECT
    CAST(Fecha AS DATE) AS FechaActividad,
    COUNT(*) AS TotalOperaciones
FROM Auditoria
GROUP BY CAST(Fecha AS DATE)
ORDER BY FechaActividad DESC;
GO


--------------------------------------------7. ACTIVIDAD DE UNA TABLA ESPECÍFICA
SELECT *
FROM Auditoria
WHERE TablaAfectada = 'Cuentas'
ORDER BY Fecha DESC;
GO

---------------------------------------------8. DETECTAR ACTIVIDAD SOSPECHOSA
SELECT
    UsuarioSistema,
    COUNT(*) AS OperacionesUltimaHora
FROM Auditoria
WHERE Fecha >= DATEADD(HOUR,-1,GETDATE())
GROUP BY UsuarioSistema
HAVING COUNT(*) > 50;
GO
