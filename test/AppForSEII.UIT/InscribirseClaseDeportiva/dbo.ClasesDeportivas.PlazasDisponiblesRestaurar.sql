--restablecemos las plazas del conjunto de datos de prueba
--después de ejecutar la prueba funcional del FA0
--asignamos a cada clase sus plazas predeterminadas
UPDATE [dbo].[ClasesDeportivas]
SET [PlazasDisponibles] =
    CASE [Id]
        WHEN 1 THEN 0
        WHEN 2 THEN 6
        WHEN 3 THEN 8
        WHEN 4 THEN 0
    END
WHERE [Id] IN (1, 2, 3, 4);