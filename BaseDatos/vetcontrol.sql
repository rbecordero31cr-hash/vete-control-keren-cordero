DROP DATABASE IF EXISTS vetcontrol;

CREATE DATABASE vetcontrol
CHARACTER SET utf8mb4
COLLATE utf8mb4_spanish_ci;

USE vetcontrol;

-- Tabla especie
CREATE TABLE especie (
    id_especie INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL UNIQUE
);

-- Tabla servicio
CREATE TABLE servicio (
    id_servicio INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40) NOT NULL UNIQUE,
    costo_base DECIMAL(10,2) NOT NULL
);

-- Tabla mascota
CREATE TABLE mascota (
    id_mascota INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    nombre VARCHAR(40) NOT NULL UNIQUE,
    id_especie INT NOT NULL,
    edad INT NOT NULL,
    peso DECIMAL(5,2) NOT NULL,
    sexo CHAR(1) NOT NULL,
    id_servicio INT NOT NULL,
    fecha_registro DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (id_especie) REFERENCES especie(id_especie),
    FOREIGN KEY (id_servicio) REFERENCES servicio(id_servicio)
);

-- Insertar especies
INSERT INTO especie (nombre) VALUES
('Perro'),
('Gato'),
('Conejo');

-- Insertar servicios
INSERT INTO servicio (nombre, costo_base) VALUES
('Consulta general', 15000.00),
('Vacunación', 20000.00),
('Desparasitación', 10000.00),
('Baño', 12000.00);

-- Insertar mascotas
INSERT INTO mascota (nombre, id_especie, edad, peso, sexo, id_servicio) VALUES
('Luna', 2, 3, 4.5, 'H', 1),
('Kira', 1, 0, 8.2, 'H', 2),
('Rocky', 1, 10, 30, 'M', 4),
('Milo', 3, 2, 1.8, 'M', 3),
('Mishi', 2, 5, 4, 'H', 4),
('Thor', 1, 4, 28, 'M', 3),
('Toby', 1, 9, 8, 'M', 3);

-- Verificar los registros
SELECT * FROM especie;
SELECT * FROM servicio;
SELECT * FROM mascota;