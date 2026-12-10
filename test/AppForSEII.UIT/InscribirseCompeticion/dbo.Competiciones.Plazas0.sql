
-- Preparamos la base de datos para la prueba funcional UC3_19.
-- Dejamos sin plazas disponibles el Torneo de Baloncesto UCLM
-- para comprobar que no se permite guardar la inscripción.

UPDATE [dbo].[Competiciones]
SET [Plazas] = 0;
