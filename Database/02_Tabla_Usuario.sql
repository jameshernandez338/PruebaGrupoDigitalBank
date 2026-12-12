USE PruebaUsuarios;
GO

IF OBJECT_ID(N'dbo.Usuario', N'U') IS NULL
BEGIN
	CREATE TABLE dbo.Usuario
	(
		IdUsuario       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Usuario PRIMARY KEY,
		Nombre          VARCHAR(100)      NOT NULL,
		FechaNacimiento DATE              NOT NULL,
		Sexo            CHAR(1)           NOT NULL,
		CONSTRAINT CK_Usuario_Sexo CHECK (Sexo IN ('M', 'F'))
	);
END
GO
