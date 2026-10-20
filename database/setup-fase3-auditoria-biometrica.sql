USE [dbControlAccesoBatallon];
GO

IF OBJECT_ID(N'dbo.AuditoriaBiometrica', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AuditoriaBiometrica
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AuditoriaBiometrica PRIMARY KEY,
        Fecha DATETIME NOT NULL CONSTRAINT DF_AuditoriaBiometrica_Fecha DEFAULT (GETDATE()),
        IdUsuarioOperador INT NOT NULL,
        DocumentoEvaluado NVARCHAR(50) NULL,
        IdPersonal INT NULL,
        MetodoValidacion NVARCHAR(50) NOT NULL,
        ResultadoValidacion NVARCHAR(50) NOT NULL,
        PruebaDeVidaSuperada BIT NOT NULL CONSTRAINT DF_AuditoriaBiometrica_Vida DEFAULT (0),
        IndiceVida FLOAT NOT NULL CONSTRAINT DF_AuditoriaBiometrica_IndiceVida DEFAULT (0.0),
        DetallePruebaVida NVARCHAR(500) NULL,
        DistanciaChi2 FLOAT NULL,
        ConfianzaBiometrica FLOAT NULL,
        NivelSeguridad NVARCHAR(30) NULL,
        RostrosDetectados INT NOT NULL CONSTRAINT DF_AuditoriaBiometrica_Rostros DEFAULT (1),
        AdvertenciaMultiplesRostros BIT NOT NULL CONSTRAINT DF_AuditoriaBiometrica_MultiRostros DEFAULT (0),
        RutaEvidenciaFoto NVARCHAR(500) NULL,
        IpTerminal NVARCHAR(64) NULL,
        Observaciones NVARCHAR(1000) NULL,
        CONSTRAINT FK_AuditoriaBiometrica_Usuario FOREIGN KEY (IdUsuarioOperador) REFERENCES dbo.Usuario(Id),
        CONSTRAINT FK_AuditoriaBiometrica_Personal FOREIGN KEY (IdPersonal) REFERENCES dbo.Personal(Id)
    );

    CREATE NONCLUSTERED INDEX IX_AuditoriaBiometrica_Fecha ON dbo.AuditoriaBiometrica (Fecha DESC);
    CREATE NONCLUSTERED INDEX IX_AuditoriaBiometrica_Resultado ON dbo.AuditoriaBiometrica (ResultadoValidacion, Fecha DESC);
    CREATE NONCLUSTERED INDEX IX_AuditoriaBiometrica_Documento ON dbo.AuditoriaBiometrica (DocumentoEvaluado);

    PRINT 'Tabla dbo.AuditoriaBiometrica creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'Tabla dbo.AuditoriaBiometrica ya existe.';
END;
GO
