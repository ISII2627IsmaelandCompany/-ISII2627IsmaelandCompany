--restablecemos las plazas del conjunto de datos de prueba
--después de ejecutar la prueba funcional del FA0
--asignamos a cada clase sus plazas predeterminadas

UPDATE [dbo].[ClasesDeportivas]
SET [PlazasDisponibles] =
    CASE [Id]
        WHEN 1 THEN 20
        WHEN 2 THEN 15
        WHEN 3 THEN 10
        WHEN 4 THEN 0
    END
WHERE [Id] IN (1, 2, 3, 4);