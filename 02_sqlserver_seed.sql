/* ============================================================
   02_sqlserver_seed.sql
   Precarga de los 4 tipos de beca del programa "Joven Lourdes"
   ============================================================ */

USE SisBecas_DB;
GO

SET IDENTITY_INSERT dbo.tipos_beca ON;
GO

INSERT INTO dbo.tipos_beca (id_tipo, nombre, monto_mensual, cupo_anual, activo) VALUES
    (1, 'Técnica',        50.00,  30, 1),
    (2, 'Universitaria', 100.00,  20, 1),
    (3, 'Complementaria', 30.00,  50, 1),
    (4, 'Excelencia',    150.00,  10, 1);
GO

SET IDENTITY_INSERT dbo.tipos_beca OFF;
GO
