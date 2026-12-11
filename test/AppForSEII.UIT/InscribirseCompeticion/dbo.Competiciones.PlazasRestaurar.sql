
-- Restablecemos las plazas del conjunto de datos de prueba
-- después de ejecutar la prueba funcional UC3_19.
-- Asignamos al Torneo de Baloncesto UCLM sus plazas originales.

UPDATE [dbo].[Competiciones]
SET [Plazas] =
    CASE [Id]
        WHEN 1 THEN 24
        WHEN 2 THEN 15
        WHEN 3 THEN 10
    END
WHERE [Id] IN (1, 2, 3);

