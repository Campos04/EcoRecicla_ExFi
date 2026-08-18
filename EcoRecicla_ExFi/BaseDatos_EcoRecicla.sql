-- Examen Final C# - Sistema de Gestion de Reciclaje
-- SQL Server / LocalDB

USE master;
GO

IF DB_ID('EcoReciclaDB') IS NULL
    CREATE DATABASE EcoReciclaDB;
GO

USE EcoReciclaDB;
GO

IF OBJECT_ID('dbo.Canjes', 'U') IS NOT NULL DROP TABLE dbo.Canjes;
IF OBJECT_ID('dbo.RegistrosReciclaje', 'U') IS NOT NULL DROP TABLE dbo.RegistrosReciclaje;
IF OBJECT_ID('dbo.Recompensas', 'U') IS NOT NULL DROP TABLE dbo.Recompensas;
IF OBJECT_ID('dbo.MaterialesReciclables', 'U') IS NOT NULL DROP TABLE dbo.MaterialesReciclables;
IF OBJECT_ID('dbo.Usuarios', 'U') IS NOT NULL DROP TABLE dbo.Usuarios;
GO

CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(120) NOT NULL UNIQUE,
    Comunidad NVARCHAR(80) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT 1,
    FechaRegistro DATETIME2 NOT NULL CONSTRAINT DF_Usuarios_Fecha DEFAULT SYSDATETIME()
);
GO

CREATE TABLE MaterialesReciclables (
    IdMaterial INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(80) NOT NULL,
    Categoria NVARCHAR(50) NOT NULL,
    PuntosPorKg DECIMAL(8,2) NOT NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Materiales_Activo DEFAULT 1,
    CONSTRAINT CK_Materiales_Puntos CHECK (PuntosPorKg >= 0),
    CONSTRAINT UQ_Materiales_NombreCategoria UNIQUE (Nombre, Categoria)
);
GO

CREATE TABLE Recompensas (
    IdRecompensa INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Descripcion NVARCHAR(180) NULL,
    PuntosRequeridos INT NOT NULL,
    Stock INT NOT NULL,
    Activa BIT NOT NULL CONSTRAINT DF_Recompensas_Activa DEFAULT 1,
    CONSTRAINT CK_Recompensas_Puntos CHECK (PuntosRequeridos > 0),
    CONSTRAINT CK_Recompensas_Stock CHECK (Stock >= 0)
);
GO

CREATE TABLE RegistrosReciclaje (
    IdRegistro INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    IdMaterial INT NOT NULL,
    CantidadKg DECIMAL(10,2) NOT NULL,
    PuntosObtenidos INT NOT NULL,
    FechaRegistro DATE NOT NULL,
    CONSTRAINT CK_Registros_Cantidad CHECK (CantidadKg > 0),
    CONSTRAINT CK_Registros_Puntos CHECK (PuntosObtenidos >= 0),
    CONSTRAINT FK_Registros_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    CONSTRAINT FK_Registros_Materiales FOREIGN KEY (IdMaterial) REFERENCES MaterialesReciclables(IdMaterial)
);
GO

CREATE TABLE Canjes (
    IdCanje INT IDENTITY(1,1) PRIMARY KEY,
    IdUsuario INT NOT NULL,
    IdRecompensa INT NOT NULL,
    PuntosUsados INT NOT NULL,
    FechaCanje DATETIME2 NOT NULL CONSTRAINT DF_Canjes_Fecha DEFAULT SYSDATETIME(),
    CONSTRAINT CK_Canjes_Puntos CHECK (PuntosUsados > 0),
    CONSTRAINT FK_Canjes_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    CONSTRAINT FK_Canjes_Recompensas FOREIGN KEY (IdRecompensa) REFERENCES Recompensas(IdRecompensa)
);
GO

CREATE INDEX IX_Registros_Usuario ON RegistrosReciclaje(IdUsuario);
CREATE INDEX IX_Registros_Material ON RegistrosReciclaje(IdMaterial);
CREATE INDEX IX_Canjes_Usuario ON Canjes(IdUsuario);
GO

INSERT INTO Usuarios (Nombre, Correo, Comunidad) VALUES
('Andrea Solano', 'andrea@ecorecicla.local', 'Barrio Central'),
('Kevin Mora', 'kevin@ecorecicla.local', 'Los Angeles'),
('Maria Fernanda Ruiz', 'maria@ecorecicla.local', 'San Martin'),
('Daniel Vargas', 'daniel@ecorecicla.local', 'Barrio Jesus');

INSERT INTO MaterialesReciclables (Nombre, Categoria, PuntosPorKg) VALUES
('Botellas PET', 'Plastico', 12),
('Carton limpio', 'Papel y carton', 8),
('Botellas de vidrio', 'Vidrio', 10),
('Latas de aluminio', 'Metal', 20),
('Papel blanco', 'Papel y carton', 7),
('Cable y pequeno electronico', 'Electronico', 25);

INSERT INTO Recompensas (Nombre, Descripcion, PuntosRequeridos, Stock) VALUES
('Bolsa reutilizable', 'Bolsa de tela para compras diarias.', 80, 20),
('Botella reutilizable', 'Botella para reducir envases de un solo uso.', 180, 12),
('Kit de semillas', 'Semillas y sustrato para una pequena huerta.', 250, 8),
('Cupon de comercio local', 'Cupon simbolico para un negocio participante.', 400, 5);

INSERT INTO RegistrosReciclaje (IdUsuario, IdMaterial, CantidadKg, PuntosObtenidos, FechaRegistro) VALUES
(1, 1, 3.50, 42, DATEADD(DAY, -8, CAST(GETDATE() AS DATE))),
(2, 4, 2.10, 42, DATEADD(DAY, -7, CAST(GETDATE() AS DATE))),
(3, 2, 6.25, 50, DATEADD(DAY, -6, CAST(GETDATE() AS DATE))),
(1, 3, 4.00, 40, DATEADD(DAY, -5, CAST(GETDATE() AS DATE))),
(4, 1, 5.80, 70, DATEADD(DAY, -4, CAST(GETDATE() AS DATE))),
(3, 6, 1.20, 30, DATEADD(DAY, -3, CAST(GETDATE() AS DATE))),
(2, 2, 7.00, 56, DATEADD(DAY, -2, CAST(GETDATE() AS DATE))),
(1, 4, 2.50, 50, DATEADD(DAY, -1, CAST(GETDATE() AS DATE)));
GO
