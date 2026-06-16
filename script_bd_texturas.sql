-- Crear base de datos
CREATE DATABASE ClasificadorDB;
GO

USE ClasificadorDB;
GO

-- Tabla de texturas/firmas espectrales
CREATE TABLE FirmasEspectrales (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Nombre VARCHAR(50) NOT NULL,
    R INT NOT NULL,
    G INT NOT NULL,
    B INT NOT NULL,
    Textura DECIMAL(10,2) NOT NULL,
    ColorR INT NOT NULL,
    ColorG INT NOT NULL,
    ColorB INT NOT NULL,
    ColorA INT NOT NULL
);
GO

-- Insertar todas las superficies con sus valores finales
INSERT INTO FirmasEspectrales (Nombre, R, G, B, Textura, ColorA, ColorR, ColorG, ColorB)
VALUES 
    ('Césped',   60,  140,  40,  40.0, 120, 34,  139, 34),
    ('Tierra',   160, 100,  50,  30.0, 120, 160, 82,  45),
    ('Cemento',  190, 190, 190, 8.0,  120, 169, 169, 169),
    ('Asfalto',  40,  40,  40,  5.0,  120, 47,  79,  79),
    ('Arena',    200, 180, 140, 45.0, 120, 210, 180, 140);
GO

-- Verificar el resultado final
SELECT * FROM FirmasEspectrales;
GO