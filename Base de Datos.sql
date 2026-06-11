CREATE DATABASE BANCO_BIGDATA;
GO

USE BANCO_BIGDATA;
GO

CREATE TABLE Clientes
(
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Cedula VARCHAR(20) UNIQUE NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Apellido VARCHAR(100) NOT NULL,
    Direccion VARCHAR(200),
    Telefono VARCHAR(20),
    Correo VARCHAR(100),
    FechaRegistro DATETIME DEFAULT GETDATE()
);


CREATE TABLE Cuentas
(
    IdCuenta INT IDENTITY(1,1) PRIMARY KEY,
    NumeroCuenta VARCHAR(20) UNIQUE NOT NULL,
    TipoCuenta VARCHAR(50) NOT NULL,
    Saldo DECIMAL(18,2) DEFAULT 0,
    Estado VARCHAR(20) DEFAULT 'ACTIVA',

    IdCliente INT NOT NULL,

    CONSTRAINT FK_Cuentas_Clientes
    FOREIGN KEY(IdCliente)
    REFERENCES Clientes(IdCliente)
);


CREATE TABLE Tarjetas
(
    IdTarjeta INT IDENTITY(1,1) PRIMARY KEY,

    NumeroTarjeta VARCHAR(30) UNIQUE NOT NULL,
    TipoTarjeta VARCHAR(30),

    LimiteCredito DECIMAL(18,2),

    SaldoUtilizado DECIMAL(18,2) DEFAULT 0,

    Estado VARCHAR(20) DEFAULT 'ACTIVA',

    IdCliente INT NOT NULL,

    CONSTRAINT FK_Tarjetas_Clientes
    FOREIGN KEY(IdCliente)
    REFERENCES Clientes(IdCliente)
);


CREATE TABLE Prestamos
(
    IdPrestamo INT IDENTITY(1,1) PRIMARY KEY,

    Monto DECIMAL(18,2),

    TasaInteres DECIMAL(5,2),

    PlazoMeses INT,

    CuotaMensual DECIMAL(18,2),

    Estado VARCHAR(20) DEFAULT 'ACTIVO',

    FechaPrestamo DATETIME DEFAULT GETDATE(),

    IdCliente INT NOT NULL,

    CONSTRAINT FK_Prestamos_Clientes
    FOREIGN KEY(IdCliente)
    REFERENCES Clientes(IdCliente)
);



CREATE TABLE Movimientos
(
    IdMovimiento BIGINT IDENTITY(1,1) PRIMARY KEY,

    FechaMovimiento DATETIME DEFAULT GETDATE(),

    TipoMovimiento VARCHAR(50),

    Monto DECIMAL(18,2),

    Descripcion VARCHAR(300),

    IdCuenta INT NOT NULL,

    CONSTRAINT FK_Movimientos_Cuentas
    FOREIGN KEY(IdCuenta)
    REFERENCES Cuentas(IdCuenta)
);


CREATE TABLE Auditoria
(
    IdAuditoria BIGINT IDENTITY(1,1) PRIMARY KEY,

    UsuarioSistema VARCHAR(100),

    TablaAfectada VARCHAR(100),

    Operacion VARCHAR(50),

    Fecha DATETIME DEFAULT GETDATE(),

    Registro VARCHAR(MAX)
);


--Verificar que todo quedó creado
SELECT * FROM Clientes;
SELECT * FROM Cuentas;
SELECT * FROM Tarjetas;
SELECT * FROM Prestamos;
SELECT * FROM Movimientos;
SELECT * FROM Auditoria;


