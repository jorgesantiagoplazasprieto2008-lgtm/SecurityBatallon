IF DB_ID(N'dbControlAccesoBatallon') IS NULL
BEGIN
    CREATE DATABASE [dbControlAccesoBatallon];
END;
GO

USE [dbControlAccesoBatallon];
GO

IF OBJECT_ID(N'dbo.TipoRol', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TipoRol
    (
        Id INT NOT NULL CONSTRAINT PK_TipoRol PRIMARY KEY,
        Nombre NVARCHAR(80) NOT NULL CONSTRAINT UQ_TipoRol_Nombre UNIQUE
    );
END;
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Usuario
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
        Nombre NVARCHAR(120) NOT NULL,
        Email NVARCHAR(256) NOT NULL CONSTRAINT UQ_Usuario_Email UNIQUE,
        [Contraseña] NVARCHAR(512) NOT NULL,
        IdRol INT NOT NULL,
        Activo BIT NOT NULL CONSTRAINT DF_Usuario_Activo DEFAULT (1),
        UltimoAcceso DATETIME NULL,
        CONSTRAINT FK_Usuario_TipoRol FOREIGN KEY (IdRol) REFERENCES dbo.TipoRol(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.TipoPersonal', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TipoPersonal
    (
        Id INT NOT NULL CONSTRAINT PK_TipoPersonal PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Activo BIT NOT NULL CONSTRAINT DF_TipoPersonal_Activo DEFAULT (1)
    );
END;
GO

IF OBJECT_ID(N'dbo.Unidad', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Unidad
    (
        Id INT NOT NULL CONSTRAINT PK_Unidad PRIMARY KEY,
        Nombre NVARCHAR(120) NOT NULL,
        Tipo NVARCHAR(80) NULL,
        Activo BIT NOT NULL CONSTRAINT DF_Unidad_Activo DEFAULT (1)
    );
END;
GO

IF OBJECT_ID(N'dbo.Rango', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Rango
    (
        Id INT NOT NULL CONSTRAINT PK_Rango PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        NivelJerarquico INT NOT NULL CONSTRAINT DF_Rango_Nivel DEFAULT (0),
        IdTipoPersonal INT NOT NULL,
        Activo BIT NOT NULL CONSTRAINT DF_Rango_Activo DEFAULT (1),
        CONSTRAINT FK_Rango_TipoPersonal FOREIGN KEY (IdTipoPersonal) REFERENCES dbo.TipoPersonal(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.Personal', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Personal
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Personal PRIMARY KEY,
        CedulaCivil NVARCHAR(30) NOT NULL,
        CedulaMilitar NVARCHAR(30) NULL,
        Nombres NVARCHAR(100) NOT NULL,
        Apellidos NVARCHAR(100) NOT NULL,
        Correo NVARCHAR(256) NULL,
        Telefono NVARCHAR(40) NULL,
        Foto NVARCHAR(260) NULL,
        IdUnidad INT NOT NULL,
        IdTipoPersonal INT NOT NULL,
        IdRango INT NULL,
        CodigoAcceso NVARCHAR(80) NULL,
        FechaIngreso DATETIME NOT NULL CONSTRAINT DF_Personal_FechaIngreso DEFAULT (GETDATE()),
        Activo BIT NOT NULL CONSTRAINT DF_Personal_Activo DEFAULT (1),
        EsInterno BIT NOT NULL CONSTRAINT DF_Personal_EsInterno DEFAULT (1),
        EstadoPresencia NVARCHAR(30) NOT NULL CONSTRAINT DF_Personal_EstadoPresencia DEFAULT (N'FUERA'),
        UltimoCambioEstado DATETIME NULL,
        CONSTRAINT UQ_Personal_CedulaCivil UNIQUE (CedulaCivil),
        CONSTRAINT FK_Personal_Unidad FOREIGN KEY (IdUnidad) REFERENCES dbo.Unidad(Id),
        CONSTRAINT FK_Personal_TipoPersonal FOREIGN KEY (IdTipoPersonal) REFERENCES dbo.TipoPersonal(Id),
        CONSTRAINT FK_Personal_Rango FOREIGN KEY (IdRango) REFERENCES dbo.Rango(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.TipoAcceso', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TipoAcceso
    (
        Id INT NOT NULL CONSTRAINT PK_TipoAcceso PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.PuntoControl', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PuntoControl
    (
        Id INT NOT NULL CONSTRAINT PK_PuntoControl PRIMARY KEY,
        Nombre NVARCHAR(100) NOT NULL,
        Ubicacion NVARCHAR(200) NULL,
        Activo BIT NOT NULL CONSTRAINT DF_PuntoControl_Activo DEFAULT (1)
    );
END;
GO

IF OBJECT_ID(N'dbo.RegistroAcceso', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.RegistroAcceso
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_RegistroAcceso PRIMARY KEY,
        TipoMovimiento NVARCHAR(10) NOT NULL,
        FechaHora DATETIME NOT NULL CONSTRAINT DF_RegistroAcceso_FechaHora DEFAULT (GETDATE()),
        IdpuntoControl INT NULL,
        IdTipoAcceso INT NULL,
        IdPersonal INT NULL,
        IdVehiculo INT NULL,
        Observaciones NVARCHAR(1000) NULL,
        CONSTRAINT FK_RegistroAcceso_PuntoControl FOREIGN KEY (IdpuntoControl) REFERENCES dbo.PuntoControl(Id),
        CONSTRAINT FK_RegistroAcceso_TipoAcceso FOREIGN KEY (IdTipoAcceso) REFERENCES dbo.TipoAcceso(Id),
        CONSTRAINT FK_RegistroAcceso_Personal FOREIGN KEY (IdPersonal) REFERENCES dbo.Personal(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.SesionUsuario', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SesionUsuario
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SesionUsuario PRIMARY KEY,
        IdUsuario INT NOT NULL,
        FechaInicio DATETIME NOT NULL CONSTRAINT DF_SesionUsuario_FechaInicio DEFAULT (GETDATE()),
        FechaFin DATETIME NULL,
        IpEquipo NVARCHAR(64) NULL,
        CONSTRAINT FK_SesionUsuario_Usuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(Id)
    );
END;
GO

IF OBJECT_ID(N'dbo.Auditoria', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Auditoria
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Auditoria PRIMARY KEY,
        Fecha DATETIME NOT NULL CONSTRAINT DF_Auditoria_Fecha DEFAULT (GETDATE()),
        IdUsuario INT NOT NULL,
        Modulo NVARCHAR(100) NOT NULL,
        Accion NVARCHAR(100) NOT NULL,
        IdRegistro INT NULL,
        Descripcion NVARCHAR(1000) NULL,
        IpEquipo NVARCHAR(64) NULL,
        CONSTRAINT FK_Auditoria_Usuario FOREIGN KEY (IdUsuario) REFERENCES dbo.Usuario(Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TipoRol WHERE Id = 1)
    INSERT INTO dbo.TipoRol (Id, Nombre) VALUES (1, N'Guardia');
IF NOT EXISTS (SELECT 1 FROM dbo.TipoRol WHERE Id = 2)
    INSERT INTO dbo.TipoRol (Id, Nombre) VALUES (2, N'Administrador');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TipoPersonal WHERE Id = 1)
    INSERT INTO dbo.TipoPersonal (Id, Nombre, Activo) VALUES (1, N'Personal Militar', 1);
IF NOT EXISTS (SELECT 1 FROM dbo.TipoPersonal WHERE Id = 1004)
    INSERT INTO dbo.TipoPersonal (Id, Nombre, Activo) VALUES (1004, N'Visitante Temporal', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Unidad WHERE Id = 1)
    INSERT INTO dbo.Unidad (Id, Nombre, Tipo, Activo) VALUES (1, N'Unidad de Pruebas', N'Batallón', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Rango WHERE Id = 1)
    INSERT INTO dbo.Rango (Id, Nombre, NivelJerarquico, IdTipoPersonal, Activo)
    VALUES (1, N'Oficial de Prueba', 1, 1, 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TipoAcceso WHERE Id = 1)
    INSERT INTO dbo.TipoAcceso (Id, Nombre) VALUES (1, N'Personal interno');
IF NOT EXISTS (SELECT 1 FROM dbo.TipoAcceso WHERE Id = 7)
    INSERT INTO dbo.TipoAcceso (Id, Nombre) VALUES (7, N'Visitante autorizado');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.PuntoControl WHERE Id = 1)
    INSERT INTO dbo.PuntoControl (Id, Nombre, Ubicacion, Activo)
    VALUES (1, N'Acceso de Prueba', N'Entrada principal', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Usuario WHERE Email = N'guardia.prueba@batallon.local')
BEGIN
    INSERT INTO dbo.Usuario (Nombre, Email, [Contraseña], IdRol, Activo)
    VALUES
    (
        N'Guardia de Prueba',
        N'guardia.prueba@batallon.local',
        N'PBKDF2$10000$ih1vS5wuc1Ck+G0TtXLJAQ==$NxD1eI5b1wB1Cqe7Dh2Ccg+nm4heItwmr1vElTOV1ew=',
        1,
        1
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Personal WHERE CedulaCivil = N'10296447525')
BEGIN
    INSERT INTO dbo.Personal
        (CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, Foto, IdUnidad, IdTipoPersonal, IdRango, CodigoAcceso, Activo, EsInterno)
    VALUES
        (N'10296447525', N'BAT-TEST-001', N'Prueba', N'Uno', N'prueba1@batallon.local', N'000000001', N'10296447525.jpg', 1, 1, 1, N'PRUEBA-001', 1, 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Personal WHERE CedulaCivil = N'10549232445')
BEGIN
    INSERT INTO dbo.Personal
        (CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, Foto, IdUnidad, IdTipoPersonal, IdRango, CodigoAcceso, Activo, EsInterno)
    VALUES
        (N'10549232445', N'BAT-TEST-002', N'Prueba', N'Dos', N'prueba2@batallon.local', N'000000002', N'10549232445.jpg', 1, 1, 1, N'PRUEBA-002', 1, 1);
END;

IF NOT EXISTS (SELECT 1 FROM dbo.Personal WHERE CedulaCivil = N'1234567891')
BEGIN
    INSERT INTO dbo.Personal
        (CedulaCivil, CedulaMilitar, Nombres, Apellidos, Correo, Telefono, Foto, IdUnidad, IdTipoPersonal, IdRango, CodigoAcceso, Activo, EsInterno)
    VALUES
        (N'1234567891', N'BAT-TEST-003', N'Prueba', N'Tres', N'prueba3@batallon.local', N'000000003', N'1234567891.jpeg', 1, 1, 1, N'PRUEBA-003', 1, 1);
END;
GO

SELECT N'Base de prueba preparada' AS Resultado;
SELECT Email FROM dbo.Usuario WHERE Email = N'guardia.prueba@batallon.local';
SELECT CedulaCivil, Foto FROM dbo.Personal ORDER BY CedulaCivil;
GO
