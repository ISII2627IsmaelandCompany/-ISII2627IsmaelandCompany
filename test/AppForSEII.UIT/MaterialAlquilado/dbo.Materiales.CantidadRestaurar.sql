-- Restauramos el stock inicial del material 1 tras ejecutar la prueba funcional del AF1
UPDATE [dbo].[Materials]
SET [Cantidad] = 10
WHERE [IdMaterial] = 1;
