USE vetcontrol;

-- Mostrar todas las especies
SELECT * FROM especie;

-- Mostrar todos los servicios
SELECT * FROM servicio;

-- Mostrar todas las mascotas
SELECT * FROM mascota;

-- Mostrar los perros
SELECT nombre, edad, peso
FROM mascota
WHERE id_especie = 1;

-- Mostrar mascotas Senior (edad >= 8)
SELECT nombre, edad
FROM mascota
WHERE edad >= 8;

--  Mostrar mascotas con peso mayor a 20 kg
SELECT nombre, peso
FROM mascota
WHERE peso > 20;

-- Probar nombre duplicado. Se espera Error 1062
INSERT INTO mascota (nombre, id_especie, edad, peso, sexo, id_servicio)
VALUES ('luna', 2, 3, 4.5, 'H', 1);

-- Probar servicio inexistente. Se espera Error 1452
INSERT INTO mascota (nombre, id_especie, edad, peso, sexo, id_servicio)
VALUES ('PruebaFK', 1, 2, 5.0, 'M', 9);

-- Probar eliminación de especie relacionada. Se espera Error 1451
DELETE FROM especie
WHERE id_especie = 2;

-- Eliminar solamente a Milo
DELETE FROM mascota
WHERE id_mascota = 4;

-- Comprobar que quedan 6 mascotas
SELECT * FROM mascota;

-- Probar modo seguro. Se espera Error 1175
DELETE FROM mascota;

-- Probar eliminar especie relacionada. Se espera Error 3730
DROP TABLE especie;

-- Eliminar la tabla mascota
DROP TABLE mascota;

-- Comprobar que quedan especie y servicio
SHOW TABLES;