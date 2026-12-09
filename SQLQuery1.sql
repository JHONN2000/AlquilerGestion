USE [Gestion cuartos ];
GO

-- =============================================
-- HOJA 4: VISTAS OPERATIVAS
-- Modelo unificado: usuario, cuarto y pago
-- =============================================

DROP VIEW IF EXISTS vw_Deudas;
DROP VIEW IF EXISTS vw_Interesados;
GO

CREATE OR ALTER VIEW vw_CuartosDisponibles AS
SELECT c.id_cuarto,
       c.fotos,
       c.precio,
       u.nombre AS administrador,
       u.numero_carnet AS carnet_administrador
FROM cuarto c
LEFT JOIN usuario u ON c.id_principal = u.id_principal
WHERE c.estado = 'libre';
GO

CREATE OR ALTER VIEW vw_CuartosOcupados AS
SELECT c.id_cuarto,
       c.fotos,
       c.precio,
       u.id_principal AS id_inquilino,
       u.nombre AS inquilino,
       u.numero_carnet,
       u.numero_celular
FROM cuarto c
INNER JOIN usuario u ON c.id_inquilino = u.id_principal
WHERE c.estado = 'ocupado';
GO

CREATE OR ALTER VIEW vw_Pagos AS
SELECT p.id_pagos,
       p.fecha_pago,
       p.monto,
       p.qr,
       u.id_principal AS id_inquilino,
       u.nombre AS inquilino,
       u.numero_carnet,
       u.numero_celular
FROM pago p
INNER JOIN usuario u ON p.id_inquilino = u.id_principal;
GO

CREATE OR ALTER VIEW vw_AlquilerMensualInquilinos AS
SELECT u.id_principal AS id_inquilino,
       u.nombre AS inquilino,
       u.numero_carnet,
       u.numero_celular,
       COUNT(c.id_cuarto) AS cuartos_ocupados,
       COALESCE(SUM(c.precio), 0) AS total_mensual_cuartos
FROM usuario u
INNER JOIN cuarto c ON u.id_principal = c.id_inquilino
WHERE c.estado = 'ocupado'
GROUP BY u.id_principal, u.nombre, u.numero_carnet, u.numero_celular;
GO

CREATE OR ALTER VIEW vw_InquilinosSinCuarto AS
SELECT u.id_principal AS id_inquilino,
       u.nombre,
       u.numero_carnet,
       u.numero_celular
FROM usuario u
LEFT JOIN cuarto c ON u.id_principal = c.id_inquilino
WHERE c.id_cuarto IS NULL;
GO

CREATE OR ALTER VIEW vw_ResumenAlquiler AS
SELECT
    COUNT(*) AS total_cuartos,
    SUM(CASE WHEN estado = 'libre' THEN 1 ELSE 0 END) AS cuartos_libres,
    SUM(CASE WHEN estado = 'ocupado' THEN 1 ELSE 0 END) AS cuartos_ocupados,
    SUM(CASE WHEN estado = 'mantenimiento' THEN 1 ELSE 0 END) AS cuartos_mantenimiento,
    COALESCE(SUM(CASE WHEN estado = 'ocupado' THEN precio ELSE 0 END), 0) AS ingreso_mensual_potencial
FROM cuarto;
GO