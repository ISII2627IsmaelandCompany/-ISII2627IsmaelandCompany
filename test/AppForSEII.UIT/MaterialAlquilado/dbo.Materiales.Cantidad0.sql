-- Preparamos la base de datos para la prueba funcional del AF1
-- Establecemos la cantidad disponible del material 1 a cero
-- para comprobar que el botón Añadir aparece deshabilitado
UPDATE [dbo].[Materials]
SET [Cantidad] = 0
WHERE [IdMaterial] = 1;
