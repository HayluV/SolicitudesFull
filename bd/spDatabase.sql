---- Autenticar:
ALTER PROCEDURE spAutenticar
    @username VARCHAR(200),
    @password VARCHAR(500),
    @mensaje VARCHAR(200) OUTPUT,
    @flag INT OUTPUT,
    @idUser INT OUTPUT 
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Validar existencia de usuario
        IF NOT EXISTS (SELECT 1 FROM Usuario WHERE username = @username AND status = 1)
        BEGIN
            SET @mensaje = 'El usuario no existe o está inactivo';
            SET @flag = 0;
            SET @idUser = NULL;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Validar contraseña
        IF NOT EXISTS (SELECT 1 FROM Usuario WHERE username = @username AND password = @password AND status = 1)
        BEGIN
            SET @mensaje = 'Contraseña incorrecta';
            SET @flag = 0;
            SET @idUser = NULL;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Si pasó ambas validaciones
        SELECT @idUser = id
        FROM Usuario
        WHERE username = @username AND status = 1;

        SET @mensaje = 'Credenciales correctas';
        SET @flag = 1;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @mensaje = ERROR_MESSAGE();
        SET @flag = -1;
        SET @idUser = NULL;
    END CATCH
END
GO
----Crear Usuario
ALTER PROCEDURE spInsertUsuario
    @username varchar(500),
    @password varchar(500),
    @mensaje VARCHAR(200) OUTPUT,
    @flag INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        INSERT INTO Usuario(username, password, date_add, date_update, status) 
        VALUES (@username, @password, GETDATE(), GETDATE(), 1);

        IF @@ROWCOUNT = 0
        BEGIN
            SET @mensaje = 'No se pudo insertar la solicitud';
            SET @flag = 0;
        END
        ELSE
        BEGIN
            SET @mensaje = 'Inserción exitosa';
            SET @flag = 1;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        SET @mensaje = ERROR_MESSAGE();
        SET @flag = -1;
    END CATCH
END
GO

--Listar las solicitudes
ALTER procedure spListSolicitud
AS
begin

SELECT s.id, u.username, s.detalle, s.date_add, s.modifico 
FROM Solicitud AS s
INNER JOIN Usuario AS u
ON s.idUser = u.id 
WHERE 
s.status=1
ORDER BY s.date_update;
end

--exec spListSolicitud

-- Crear solicitudes:
ALTER PROCEDURE spInsertSolicitud
    @idUser INT,
    @detalle TEXT,
    @mensaje VARCHAR(200) OUTPUT,
    @flag INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Verificar que el usuario esté activo
        IF NOT EXISTS (SELECT 1 FROM Usuario WHERE id = @idUser AND status = 1)
        BEGIN
            SET @mensaje = 'El usuario no existe o está inactivo';
            SET @flag = 0;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Insertar solicitud
        INSERT INTO Solicitud (idUser, detalle, date_add, date_update, modifico,status) 
        VALUES (@idUser, @detalle, GETDATE(), GETDATE(),0, 1);

        -- Verificar si se insertó
        IF @@ROWCOUNT = 0
        BEGIN
            SET @mensaje = 'No se pudo insertar la solicitud';
            SET @flag = 0;
        END
        ELSE
        BEGIN
            SET @mensaje = 'Inserción exitosa';
            SET @flag = 1;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        SET @mensaje = ERROR_MESSAGE();
        SET @flag = -1;
    END CATCH
END
GO

--Actualizar solicitudes
ALTER PROCEDURE spUpdateSolicitud
    @idSolicitud INT,
    @idUser INT,
    @detalle text,
    @mensaje VARCHAR(200) OUTPUT,
    @flag INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

		--Verificar que el usuario esté activo
        IF NOT EXISTS (SELECT 1 FROM Usuario WHERE id = @idUser AND status = 1)
        BEGIN
            SET @mensaje = 'El usuario no existe o está inactivo';
            SET @flag = 0;
            ROLLBACK TRANSACTION;
            RETURN;
        END

		IF NOT EXISTS (SELECT 1 FROM Solicitud WHERE id = @idSolicitud AND status = 1)
		BEGIN
			SET @mensaje = 'La solicitud no existe o está inactiva'
			SET @flag = 0;
			ROLLBACK TRANSACTION;
			RETURN;
		END

        UPDATE Solicitud
        SET 
            idUser = @idUser,
            detalle = @detalle,
			modifico = 1,
            date_update = GETDATE()
        WHERE id = @idSolicitud;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @mensaje = 'No se encontró la solicitud con el ID especificado';
            SET @flag = 0;
        END
        ELSE
        BEGIN
            SET @mensaje = 'Actualización exitosa';
            SET @flag = 1;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        SET @mensaje = ERROR_MESSAGE();
        SET @flag = -1;
    END CATCH
END
GO 

--Eliminar Solicitud
ALTER PROCEDURE spDeleteSolicitud
    @idUser INT,
    @idSolicitud INT,
    @motivo TEXT,
    @mensaje VARCHAR(200) OUTPUT,
    @flag INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        -- Verificar que el usuario esté activo
        IF NOT EXISTS (SELECT 1 FROM Usuario WHERE id = @idUser AND status = 1)
        BEGIN
            SET @mensaje = 'El usuario no existe o está inactivo';
            SET @flag = 0;
            ROLLBACK TRANSACTION;
            RETURN;
        END

        -- Actualizar solicitud
        UPDATE Solicitud
        SET 
            status = 0,
            date_update = GETDATE()
        WHERE id = @idSolicitud;

        IF @@ROWCOUNT = 0
        BEGIN
            SET @mensaje = 'No se encontró la solicitud con el ID especificado';
            SET @flag = 0;
        END
        ELSE
        BEGIN
            -- Insertar en historial
            INSERT INTO Historial(idSolicitud, motivo, idUserDelete, date_add, status)
            SELECT 
                id, 
                @motivo, 
                @idUser, 
                GETDATE(), 
                1
            FROM Solicitud
            WHERE id = @idSolicitud;

            SET @mensaje = 'Eliminación exitosa';
            SET @flag = 1;
        END

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;

        SET @mensaje = ERROR_MESSAGE();
        SET @flag = -1;
    END CATCH
END
GO


--Listar los historiales (solicitudes eliminadas)
ALTER PROCEDURE spListHistorial
AS
BEGIN
    SELECT 
        h.idSolicitud AS codigoSolicitud, 
        ue.username AS usuarioElimino,      -- usuario que eliminó
        h.motivo, 
        us.username AS usuarioSolicitante, -- usuario que creó la solicitud
        s.detalle, 
        h.date_add 
    FROM Historial AS h
    INNER JOIN Solicitud s
        ON h.idSolicitud = s.id
	INNER JOIN Usuario us
		ON s.idUser = us.id
	INNER JOIN Usuario ue
		ON h.idUserDelete = ue.id 
    WHERE h.status = 1;
END

--exec spListHistorial