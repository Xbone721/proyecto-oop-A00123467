-- =============================================
-- Sistema Aerolinea - PostgreSQL
-- Ejecutar dentro de la base de datos "aerolinea"
-- =============================================

-- Borrar tablas si existen (primero las que tienen FK)
DROP TABLE IF EXISTS reservas;
DROP TABLE IF EXISTS vuelos;
DROP TABLE IF EXISTS pasajeros;
DROP TABLE IF EXISTS aviones;

-- ========== TABLAS ==========

CREATE TABLE aviones (
    id_avion   SERIAL PRIMARY KEY,
    matricula  VARCHAR(10) NOT NULL UNIQUE,
    modelo     VARCHAR(50) NOT NULL,
    capacidad  INT NOT NULL CHECK (capacidad > 0)
);

CREATE TABLE pasajeros (
    id_pasajero  SERIAL PRIMARY KEY,
    nombre       VARCHAR(80) NOT NULL,
    pasaporte    VARCHAR(20) NOT NULL UNIQUE,
    email        VARCHAR(80) NOT NULL UNIQUE,
    pais         VARCHAR(40) NOT NULL
);

CREATE TABLE vuelos (
    id_vuelo  SERIAL PRIMARY KEY,
    codigo    VARCHAR(10) NOT NULL UNIQUE,
    origen    VARCHAR(50) NOT NULL,
    destino   VARCHAR(50) NOT NULL,
    fecha     DATE NOT NULL,
    precio    NUMERIC(10,2) NOT NULL CHECK (precio > 0),
    estado    VARCHAR(15) NOT NULL DEFAULT 'Programado'
              CHECK (estado IN ('Programado', 'Completado', 'Cancelado')),
    id_avion  INT NOT NULL REFERENCES aviones(id_avion),
    CHECK (origen <> destino)
);

-- Tabla intermedia: muchos pasajeros <-> muchos vuelos
CREATE TABLE reservas (
    id_reserva     SERIAL PRIMARY KEY,
    id_pasajero    INT NOT NULL REFERENCES pasajeros(id_pasajero),
    id_vuelo       INT NOT NULL REFERENCES vuelos(id_vuelo),
    asiento        VARCHAR(4) NOT NULL,
    clase          VARCHAR(10) NOT NULL CHECK (clase IN ('Economica', 'Ejecutiva')),
    fecha_reserva  DATE NOT NULL DEFAULT CURRENT_DATE,
    UNIQUE (id_vuelo, asiento),      -- un asiento no se repite en un vuelo
    UNIQUE (id_vuelo, id_pasajero)   -- un pasajero reserva un vuelo una sola vez
);

-- ========== DATOS ==========

INSERT INTO aviones (matricula, modelo, capacidad) VALUES
('YV1001', 'Boeing 737-800', 189),
('YV1002', 'Airbus A320', 180),
('YV1003', 'Embraer E190', 104),
('YV1004', 'Boeing 787-9', 296),
('YV1005', 'Airbus A330-200', 250),
('YV1006', 'ATR 72-600', 70),
('YV1007', 'Boeing 737 MAX 8', 178),
('YV1008', 'Airbus A321neo', 220);

INSERT INTO pasajeros (nombre, pasaporte, email, pais) VALUES
('Maria Gonzalez', 'P100001', 'maria.gonzalez@example.com', 'Venezuela'),
('Carlos Perez', 'P100002', 'carlos.perez@example.com', 'Venezuela'),
('Ana Rodriguez', 'P100003', 'ana.rodriguez@example.com', 'Colombia'),
('Luis Martinez', 'P100004', 'luis.martinez@example.com', 'Republica Dominicana'),
('Sofia Ramirez', 'P100005', 'sofia.ramirez@example.com', 'Panama'),
('Jose Hernandez', 'P100006', 'jose.hernandez@example.com', 'Mexico'),
('Valentina Diaz', 'P100007', 'valentina.diaz@example.com', 'Venezuela'),
('Pedro Sanchez', 'P100008', 'pedro.sanchez@example.com', 'Espana'),
('Laura Torres', 'P100009', 'laura.torres@example.com', 'Colombia');

INSERT INTO vuelos (codigo, origen, destino, fecha, precio, estado, id_avion) VALUES
('AV101', 'Caracas', 'Bogota', '2026-11-10', 220.00, 'Completado', 1),
('AV102', 'Bogota', 'Caracas', '2026-11-15', 210.00, 'Completado', 1),
('AV201', 'Caracas', 'Panama', '2026-12-15', 280.00, 'Programado', 2),
('AV202', 'Panama', 'Santo Domingo', '2026-12-18', 250.00, 'Programado', 3),
('AV301', 'Caracas', 'Madrid', '2026-12-20', 950.00, 'Programado', 4),
('AV302', 'Madrid', 'Caracas', '2027-01-08', 890.00, 'Programado', 5),
('AV401', 'Maracaibo', 'Caracas', '2026-12-12', 85.00, 'Cancelado', 6),
('AV501', 'Caracas', 'Miami', '2026-12-22', 480.00, 'Programado', 7),
('AV601', 'Caracas', 'Cancun', '2027-01-15', 390.00, 'Programado', 8);

-- El vuelo 9 queda sin reservas (para probar LEFT JOIN y DELETE)
INSERT INTO reservas (id_pasajero, id_vuelo, asiento, clase, fecha_reserva) VALUES
(1, 1, '12A', 'Economica', '2026-10-01'),
(2, 1, '12B', 'Economica', '2026-10-02'),
(1, 2, '14C', 'Economica', '2026-10-01'),
(3, 3, '2A',  'Ejecutiva', '2026-11-05'),
(4, 4, '8D',  'Economica', '2026-11-07'),
(5, 5, '1A',  'Ejecutiva', '2026-11-10'),
(6, 5, '22F', 'Economica', '2026-11-12'),
(7, 5, '22E', 'Economica', '2026-11-12'),
(8, 6, '3C',  'Ejecutiva', '2026-11-20'),
(9, 7, '5B',  'Economica', '2026-11-21'),
(2, 8, '17A', 'Economica', '2026-11-25');

-- ========== CONSULTAS ==========

-- 1. WHERE: vuelos que salen de Caracas
SELECT codigo, destino, fecha, precio
FROM vuelos
WHERE origen = 'Caracas';

-- 2. ORDER BY: vuelos del mas caro al mas barato
SELECT codigo, origen, destino, precio
FROM vuelos
ORDER BY precio DESC;

-- 3. WHERE + ORDER BY: vuelos programados por fecha
SELECT codigo, origen, destino, fecha
FROM vuelos
WHERE estado = 'Programado'
ORDER BY fecha;

-- 4. GROUP BY: cantidad de pasajeros por pais
SELECT pais, COUNT(*) AS total
FROM pasajeros
GROUP BY pais
ORDER BY total DESC;

-- 5. HAVING: vuelos con 2 o mas reservas
SELECT id_vuelo, COUNT(*) AS total_reservas
FROM reservas
GROUP BY id_vuelo
HAVING COUNT(*) >= 2;

-- 6. INNER JOIN: cada vuelo con su avion
SELECT v.codigo, v.destino, a.modelo, a.capacidad
FROM vuelos v
INNER JOIN aviones a ON v.id_avion = a.id_avion;

-- 7. INNER JOIN de 3 tablas: pasajeros y sus vuelos
SELECT p.nombre, v.codigo, v.origen, v.destino, r.asiento, r.clase
FROM reservas r
INNER JOIN pasajeros p ON r.id_pasajero = p.id_pasajero
INNER JOIN vuelos v ON r.id_vuelo = v.id_vuelo
ORDER BY p.nombre;

-- 8. LEFT JOIN: todos los vuelos, aunque no tengan reservas
SELECT v.codigo, v.destino, COUNT(r.id_reserva) AS reservas
FROM vuelos v
LEFT JOIN reservas r ON v.id_vuelo = r.id_vuelo
GROUP BY v.id_vuelo, v.codigo, v.destino
ORDER BY reservas DESC;

-- 9. Subconsulta: vuelos con precio mayor al promedio
SELECT codigo, destino, precio
FROM vuelos
WHERE precio > (SELECT AVG(precio) FROM vuelos);

-- 10. JOIN + GROUP BY + HAVING: destinos con ingresos mayores a 400
SELECT v.destino, SUM(v.precio) AS ingresos
FROM vuelos v
INNER JOIN reservas r ON v.id_vuelo = r.id_vuelo
WHERE v.estado <> 'Cancelado'
GROUP BY v.destino
HAVING SUM(v.precio) > 400
ORDER BY ingresos DESC;
