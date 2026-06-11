CREATE VIEW VW_ResumenFinancieroDetalle
AS
SELECT
    C.IdCliente,
    C.Nombre,
    C.Apellido,
    CU.NumeroCuenta,
    CU.Saldo,
    P.Monto AS Prestamo,
    T.LimiteCredito
FROM Clientes C
LEFT JOIN Cuentas CU
    ON C.IdCliente = CU.IdCliente
LEFT JOIN Prestamos P
    ON C.IdCliente = P.IdCliente
LEFT JOIN Tarjetas T
    ON C.IdCliente = T.IdCliente;
GO



CREATE VIEW VW_ResumenFinancieros
AS
SELECT
    C.IdCliente,
    C.Nombre,
    C.Apellido,
    COUNT(DISTINCT CU.IdCuenta) AS TotalCuentas,
    COUNT(DISTINCT P.IdPrestamo) AS TotalPrestamos,
    COUNT(DISTINCT T.IdTarjeta) AS TotalTarjetas
FROM Clientes C
LEFT JOIN Cuentas CU
    ON C.IdCliente = CU.IdCliente
LEFT JOIN Prestamos P
    ON C.IdCliente = P.IdCliente
LEFT JOIN Tarjetas T
    ON C.IdCliente = T.IdCliente
GROUP BY
    C.IdCliente,
    C.Nombre,
    C.Apellido;
GO


-------------------------------------------------------------------------------
--PASO 4: VISTA EMPRESARIAL
CREATE VIEW VW_ResumenFinanciero
AS

SELECT

    C.Nombre,
    C.Apellido,
    CU.NumeroCuenta,
    CU.Saldo,
    P.Monto AS Prestamo,
    T.LimiteCredito

FROM Clientes C

LEFT JOIN Cuentas CU
ON C.IdCliente = CU.IdCliente

LEFT JOIN Prestamos P
ON C.IdCliente = P.IdCliente

LEFT JOIN Tarjetas T
ON C.IdCliente = T.IdCliente;
GO

SELECT *
FROM VW_ResumenFinanciero;