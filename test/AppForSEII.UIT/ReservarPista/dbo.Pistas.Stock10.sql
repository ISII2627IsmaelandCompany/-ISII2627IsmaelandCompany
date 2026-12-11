-- Preparamos la base de datos para las pruebas funcionales
-- de creación de reservas.
-- Aumentamos el stock de las pistas para permitir
-- varias reservas durante las pruebas.

UPDATE [dbo].[Pistas]
SET [Stock] = 10
WHERE [IdPista] IN (2, 3);

--Ejecutar anntes de UC1_19 Y UC1_20