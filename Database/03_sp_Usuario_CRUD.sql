USE PruebaUsuarios;
GO

-- @Accion: 'C' = Crear, 'R' = Consultar (todos o por @IdUsuario), 'U' = Modificar, 'D' = Eliminar
CREATE OR ALTER PROCEDURE dbo.sp_Usuario_CRUD
	@Accion          CHAR(1),
	@IdUsuario       INT           = NULL,
	@Nombre          VARCHAR(100)  = NULL,
	@FechaNacimiento DATE          = NULL,
	@Sexo            CHAR(1)       = NULL
AS
BEGIN
	SET NOCOUNT ON;

	IF @Accion = 'C'
	BEGIN
		INSERT INTO dbo.Usuario (Nombre, FechaNacimiento, Sexo)
		VALUES (@Nombre, @FechaNacimiento, @Sexo);

		SELECT CAST(SCOPE_IDENTITY() AS INT) AS IdUsuario;
	END
	ELSE IF @Accion = 'R'
	BEGIN
		SELECT IdUsuario, Nombre, FechaNacimiento, Sexo
		FROM dbo.Usuario
		WHERE @IdUsuario IS NULL OR IdUsuario = @IdUsuario
		ORDER BY IdUsuario;
	END
	ELSE IF @Accion = 'U'
	BEGIN
		UPDATE dbo.Usuario
		SET Nombre = @Nombre,
			FechaNacimiento = @FechaNacimiento,
			Sexo = @Sexo
		WHERE IdUsuario = @IdUsuario;

		SELECT @@ROWCOUNT AS FilasAfectadas;
	END
	ELSE IF @Accion = 'D'
	BEGIN
		DELETE FROM dbo.Usuario WHERE IdUsuario = @IdUsuario;

		SELECT @@ROWCOUNT AS FilasAfectadas;
	END
	ELSE
		THROW 50000, 'Accion no valida. Use C, R, U o D.', 1;
END
GO
