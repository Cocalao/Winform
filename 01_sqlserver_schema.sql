/* ============================================================
   01_sqlserver_schema.sql
   Programa "Beca Municipal Joven Lourdes" - Alcaldía de Colón
   Motor: SQL Server (aplicación WinForms interna)
   ============================================================ */

IF DB_ID('SisBecas_DB') IS NULL
BEGIN
    CREATE DATABASE SisBecas_DB;
END
GO

USE SisBecas_DB;
GO

-- ------------------------------------------------------------
-- Tabla: tipos_beca
-- ------------------------------------------------------------
IF OBJECT_ID('dbo.tipos_beca', 'U') IS NOT NULL
    DROP TABLE dbo.tipos_beca;
GO

CREATE TABLE dbo.tipos_beca (
    id_tipo        INT IDENTITY(1,1) PRIMARY KEY,
    nombre         VARCHAR(60)     NOT NULL,
    monto_mensual  DECIMAL(8,2)    NOT NULL,
    cupo_anual     INT             NOT NULL,
    activo         BIT             NOT NULL DEFAULT (1),
    CONSTRAINT UQ_tipos_beca_nombre UNIQUE (nombre)
);
GO

-- ------------------------------------------------------------
-- Tabla: aspirantes
-- ------------------------------------------------------------
IF OBJECT_ID('dbo.aspirantes', 'U') IS NOT NULL
    DROP TABLE dbo.aspirantes;
GO

CREATE TABLE dbo.aspirantes (
    id_aspirante        INT IDENTITY(1,1) PRIMARY KEY,
    dui                 VARCHAR(10)     NOT NULL,
    nombres             VARCHAR(60)     NOT NULL,
    apellidos           VARCHAR(60)     NOT NULL,
    fecha_nacimiento    DATE            NOT NULL,
    sexo                CHAR(1)         NOT NULL,
    telefono            VARCHAR(9)      NOT NULL,
    correo              VARCHAR(80)     NULL,
    institucion_estudio VARCHAR(100)    NOT NULL,
    promedio            DECIMAL(4,2)    NOT NULL,
    ingreso_familiar    DECIMAL(8,2)    NOT NULL,
    id_tipo             INT             NOT NULL,
    fecha_registro      DATETIME        NOT NULL DEFAULT (GETDATE()),

    CONSTRAINT UQ_aspirantes_dui UNIQUE (dui),
    CONSTRAINT CK_aspirantes_sexo CHECK (sexo IN ('F', 'M')),
    CONSTRAINT CK_aspirantes_promedio CHECK (promedio BETWEEN 6.00 AND 10.00),
    CONSTRAINT CK_aspirantes_ingreso CHECK (ingreso_familiar >= 0),
    CONSTRAINT FK_aspirantes_tipos_beca FOREIGN KEY (id_tipo)
        REFERENCES dbo.tipos_beca (id_tipo)
);
GO

CREATE INDEX IX_aspirantes_id_tipo ON dbo.aspirantes (id_tipo);
GO
