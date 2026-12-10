-- Preparamos la base de datos para la prueba funcional UC1_FA0.
-- Establecemos el stock de todas las pistas a cero.

UPDATE [dbo].[Pistas]
SET [Stock] = 0;