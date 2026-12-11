-- Preparamos la base de datos para las pruebas funcionales
-- de creación de reservas.
-- Eliminamos las reservas creadas hoy y sus pistas reservadas.

DELETE FROM [dbo].[PistaReservada]
WHERE IdReserva IN
(
    SELECT Id
    FROM [dbo].[Reservas]
    WHERE CAST(FechaReserva AS DATE) = CAST(GETDATE() AS DATE)
);

DELETE FROM [dbo].[Reservas]
WHERE CAST(FechaReserva AS DATE) = CAST(GETDATE() AS DATE);

--Lo tengo que ejecutar antes de :
-- UC1_19 – GuardarReservaCreate
--UC1_20 – GuardarVariasPistas 
--UC1_21
--UC1_22