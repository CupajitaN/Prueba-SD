IF DB_ID('PruebaSD') IS NULL
BEGIN
    CREATE DATABASE PruebaSD;
END
GO

USE PruebaSD;
GO
-- Eliminar tabla si ya existe
IF OBJECT_ID('dbo.Usuario', 'U') IS NOT NULL
    DROP TABLE dbo.Usuario;
GO

CREATE TABLE dbo.Usuario
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Nombre NVARCHAR(100) NOT NULL,
    Apellido NVARCHAR(100) NOT NULL,
    Correo NVARCHAR(200) NOT NULL
);
GO

INSERT INTO dbo.Usuario (Nombre, Apellido, Correo) VALUES
('Laura',  'García',  'laura.garcia@example.com'),
('Carlos', 'Pérez',   'carlos.perez@example.com'),
('Sofía',  'Martínez','sofia.martinez@example.com'),
('Andrés', 'López',   'andres.lopez@example.com'),
('Valeria','Ruiz',    'valeria.ruiz@example.com');
GO
