USE [dbControlAccesoBatallon];
GO

-- 1. Tabla TipoPropiedadVehiculo
IF OBJECT_ID(N'dbo.TipoPropiedadVehiculo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TipoPropiedadVehiculo
    (
        Id INT NOT NULL CONSTRAINT PK_TipoPropiedadVehiculo PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Activo BIT NOT NULL CONSTRAINT DF_TipoPropiedadVehiculo_Activo DEFAULT (1)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TipoPropiedadVehiculo WHERE Id = 1)
    INSERT INTO dbo.TipoPropiedadVehiculo (Id, Nombre, Activo) VALUES (1, N'Institucional', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TipoPropiedadVehiculo WHERE Id = 2)
    INSERT INTO dbo.TipoPropiedadVehiculo (Id, Nombre, Activo) VALUES (2, N'Particular', 1);
GO

-- 2. Tabla TipoVehiculo
IF OBJECT_ID(N'dbo.TipoVehiculo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TipoVehiculo
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_TipoVehiculo PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Activo BIT NOT NULL CONSTRAINT DF_TipoVehiculo_Activo DEFAULT (1)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TipoVehiculo WHERE Nombre = N'Automóvil')
    INSERT INTO dbo.TipoVehiculo (Nombre, Activo) VALUES (N'Automóvil', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TipoVehiculo WHERE Nombre = N'Camioneta')
    INSERT INTO dbo.TipoVehiculo (Nombre, Activo) VALUES (N'Camioneta', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TipoVehiculo WHERE Nombre = N'Camión')
    INSERT INTO dbo.TipoVehiculo (Nombre, Activo) VALUES (N'Camión', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TipoVehiculo WHERE Nombre = N'Motocicleta')
    INSERT INTO dbo.TipoVehiculo (Nombre, Activo) VALUES (N'Motocicleta', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TipoVehiculo WHERE Nombre = N'Vehículo Blindado')
    INSERT INTO dbo.TipoVehiculo (Nombre, Activo) VALUES (N'Vehículo Blindado', 1);
GO

-- 3. Tabla Vehiculo
IF OBJECT_ID(N'dbo.Vehiculo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Vehiculo
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vehiculo PRIMARY KEY,
        IdTipoVehiculo INT NOT NULL,
        IdTipoPropiedad INT NOT NULL CONSTRAINT DF_Vehiculo_TipoPropiedad DEFAULT (1),
        Placa NVARCHAR(20) NOT NULL CONSTRAINT UQ_Vehiculo_Placa UNIQUE,
        NumeroPasajeros INT NOT NULL CONSTRAINT DF_Vehiculo_Pasajeros DEFAULT (1),
        Modelo NVARCHAR(100) NOT NULL,
        Marca NVARCHAR(100) NOT NULL,
        Color NVARCHAR(50) NOT NULL,
        Activo BIT NOT NULL CONSTRAINT DF_Vehiculo_Activo DEFAULT (1),
        EstadoPresencia NVARCHAR(30) NOT NULL CONSTRAINT DF_Vehiculo_EstadoPresencia DEFAULT (N'FUERA'),
        UltimoCambioEstado DATETIME NULL,
        CONSTRAINT FK_Vehiculo_TipoVehiculo FOREIGN KEY (IdTipoVehiculo) REFERENCES dbo.TipoVehiculo(Id),
        CONSTRAINT FK_Vehiculo_TipoPropiedad FOREIGN KEY (IdTipoPropiedad) REFERENCES dbo.TipoPropiedadVehiculo(Id)
    );
END;
GO

-- 4. Tabla AsignacionPersonalVehiculo
IF OBJECT_ID(N'dbo.AsignacionPersonalVehiculo', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AsignacionPersonalVehiculo
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AsignacionPersonalVehiculo PRIMARY KEY,
        IdPersonal INT NOT NULL,
        IdVehiculo INT NOT NULL,
        Rol NVARCHAR(50) NOT NULL CONSTRAINT DF_APV_Rol DEFAULT (N'Conductor'),
        FechaInicio DATETIME NOT NULL CONSTRAINT DF_APV_FechaInicio DEFAULT (GETDATE()),
        FechaFin DATETIME NULL,
        Estado NVARCHAR(20) NOT NULL CONSTRAINT DF_APV_Estado DEFAULT (N'ACTIVA'),
        CONSTRAINT FK_APV_Personal FOREIGN KEY (IdPersonal) REFERENCES dbo.Personal(Id),
        CONSTRAINT FK_APV_Vehiculo FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculo(Id)
    );
END;
GO

-- 5. Tabla RegistroAccesoVehicular
IF OBJECT_ID(N'dbo.RegistroAccesoVehicular', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RegistroAccesoVehicular
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RegistroAccesoVehicular PRIMARY KEY,
        IdVehiculo INT NOT NULL,
        IdPersonal INT NULL,
        TipoMovimiento NVARCHAR(10) NOT NULL,
        FechaHora DATETIME NOT NULL CONSTRAINT DF_RAV_FechaHora DEFAULT (GETDATE()),
        NumeroPasajeros INT NOT NULL CONSTRAINT DF_RAV_NumeroPasajeros DEFAULT (1),
        Observaciones NVARCHAR(500) NULL,
        CONSTRAINT FK_RAV_Vehiculo FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculo(Id),
        CONSTRAINT FK_RAV_Personal FOREIGN KEY (IdPersonal) REFERENCES dbo.Personal(Id)
    );
END;
GO

-- 6. Llave foránea en RegistroAcceso hacia Vehiculo si no existe
IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_RegistroAcceso_Vehiculo')
BEGIN
    ALTER TABLE dbo.RegistroAcceso
    ADD CONSTRAINT FK_RegistroAcceso_Vehiculo FOREIGN KEY (IdVehiculo) REFERENCES dbo.Vehiculo(Id);
END;
GO

-- 7. Vehículos de prueba iniciales
IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculo WHERE Placa = N'BAT-001')
BEGIN
    INSERT INTO dbo.Vehiculo (IdTipoVehiculo, IdTipoPropiedad, Placa, NumeroPasajeros, Modelo, Marca, Color, Activo, EstadoPresencia)
    VALUES (2, 1, N'BAT-001', 5, N'Hilux 2024', N'Toyota', N'Verde Militar', 1, N'FUERA');
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculo WHERE Placa = N'BAT-002')
BEGIN
    INSERT INTO dbo.Vehiculo (IdTipoVehiculo, IdTipoPropiedad, Placa, NumeroPasajeros, Modelo, Marca, Color, Activo, EstadoPresencia)
    VALUES (3, 1, N'BAT-002', 3, N'Kodiak', N'Chevrolet', N'Camuflado', 1, N'FUERA');
END;
GO

-- 8. Asignar conductor de prueba al vehículo BAT-001 si existe
DECLARE @idPersonalTest INT = (SELECT TOP 1 Id FROM dbo.Personal WHERE CedulaCivil = N'10296447525');
DECLARE @idVehiculoTest INT = (SELECT TOP 1 Id FROM dbo.Vehiculo WHERE Placa = N'BAT-001');

IF @idPersonalTest IS NOT NULL AND @idVehiculoTest IS NOT NULL
BEGIN
    IF NOT EXISTS (SELECT 1 FROM dbo.AsignacionPersonalVehiculo WHERE IdPersonal = @idPersonalTest AND IdVehiculo = @idVehiculoTest AND Estado = N'ACTIVA')
    BEGIN
        INSERT INTO dbo.AsignacionPersonalVehiculo (IdPersonal, IdVehiculo, Rol, FechaInicio, Estado)
        VALUES (@idPersonalTest, @idVehiculoTest, N'Conductor', GETDATE(), N'ACTIVA');
    END;
END;
GO

-- 9. Asegurar usuarios Administrador y Guardia con credenciales conocidas
-- Clave para ambos usuarios de prueba: Admin123* (compatible con PBKDF2 y texto plano)
IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = N'admin@batallon.local')
BEGIN
    INSERT INTO dbo.Usuario (Nombre, Email, [Contraseña], IdRol, Activo)
    VALUES (N'Administrador Principal', N'admin@batallon.local', N'Admin123*', 2, 1);
END
ELSE
BEGIN
    UPDATE dbo.Usuario 
    SET [Contraseña] = N'Admin123*', Activo = 1 
    WHERE Email = N'admin@batallon.local';
END;

IF EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = N'guardia.prueba@batallon.local')
BEGIN
    UPDATE dbo.Usuario 
    SET [Contraseña] = N'Admin123*', Activo = 1 
    WHERE Email = N'guardia.prueba@batallon.local';
END;
GO

SELECT N'Módulo de vehículos y usuarios de prueba configurados exitosamente' AS Estado;
SELECT Id, Nombre, Email, IdRol, Activo FROM dbo.Usuario;
SELECT Id, Placa, Marca, Modelo, Color, EstadoPresencia FROM dbo.Vehiculo;
GO
