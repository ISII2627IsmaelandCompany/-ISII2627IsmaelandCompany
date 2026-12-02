--preparamos la base de datos para la prueba funcional del FA0
--establecemos las plazas disponibles de todas las clases a cero
--para comprobar el comportamiento cuando no hay clases disponibles
UPDATE [dbo].[ClasesDeportivas]
SET [PlazasDisponibles] = 0;