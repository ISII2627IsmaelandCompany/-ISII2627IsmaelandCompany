-- Restablecemos el stock original de las pistas
-- después de ejecutar la prueba funcional UC1_FA0.

UPDATE [dbo].[Pistas]
SET [Stock] =
    CASE [IdPista]
        WHEN 1 THEN 0
        WHEN 2 THEN 1
        WHEN 3 THEN 1
    END
WHERE [IdPista] IN (1, 2, 3);