USE MASTER
GO
-- ELIMINAR Y CREAR BASE DE DATOS
IF DB_ID('ProyectoEFSRT') IS NOT NULL
    DROP DATABASE ProyectoEFSRT;
GO

CREATE DATABASE ProyectoEFSRT;
GO

USE ProyectoEFSRT;
GO

-- USUARIO
CREATE TABLE Usuario (
    IdUsuario NVARCHAR(20) PRIMARY KEY,
    Correo NVARCHAR(100) NOT NULL UNIQUE,
    Contrasena NVARCHAR(100) NOT NULL,
	TipoUsuario NVARCHAR(20) NOT NULL
);
GO

-- CICLO
CREATE TABLE Ciclo (
    IdCiclo INT PRIMARY KEY CHECK(IdCiclo <7) IDENTITY (1,1),
    NumCiclo NVARCHAR(20)
);
GO

-- CARRERA
create TABLE Carrera (
    IdCarrera NVARCHAR(5) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Descripcion NVARCHAR(200)
);
GO

-- ESTUDIANTE
CREATE TABLE Estudiante (
    IdEstudiante NVARCHAR(5) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Apellido NVARCHAR(100),
    Dni NVARCHAR(8) UNIQUE CHECK (Dni LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    Email NVARCHAR(100),
    Celular NVARCHAR(9) CHECK (Celular LIKE '9[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    Direccion NVARCHAR(150),
    FechaNacimiento DATE,
    IdUsuario NVARCHAR(20) UNIQUE,
    IdCarrera NVARCHAR(5),
	IdCiclo int,
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario),
    FOREIGN KEY (IdCarrera) REFERENCES Carrera(IdCarrera),
	foreign key (IdCiclo) references Ciclo(IdCiclo)
);
GO

-- PROFESOR
CREATE TABLE Profesor (
    IdProfesor NVARCHAR(5) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Apellido NVARCHAR(100),
    Dni NVARCHAR(8) UNIQUE CHECK (Dni LIKE '[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    Email NVARCHAR(100),
    Celular NVARCHAR(9) CHECK (Celular LIKE '9[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'),
    Direccion NVARCHAR(150),
    FechaContratacion DATE,
    IdUsuario NVARCHAR(20) UNIQUE,
    FOREIGN KEY (IdUsuario) REFERENCES Usuario(IdUsuario)
);
GO

-- SEDE
CREATE TABLE Sede (
    IdSede NVARCHAR(2) PRIMARY KEY,
    Nombre NVARCHAR(100)
);
GO

-- Campus
CREATE TABLE Campus (
    IdCampus NVARCHAR(1) PRIMARY KEY,
	Nombre NVARCHAR(100),
	IdSede NVARCHAR(2),
	FOREIGN KEY (IdSede) REFERENCES Sede(IdSede)
);
GO

-- AULA
CREATE TABLE Aula (
    IdAula NVARCHAR(3) PRIMARY KEY CHECK (IdAula BETWEEN '100' AND '400'),
    IdSede NVARCHAR(2),
	IdCampus NVARCHAR(1),
    Aforo INT CHECK (Aforo < 30),
    Tipo NVARCHAR(50),
    FOREIGN KEY (IdSede) REFERENCES Sede(IdSede),
	FOREIGN KEY (IdCampus) REFERENCES Campus(IdCampus)
);
GO

-- CURSO
CREATE TABLE Curso (
    IdCurso NVARCHAR(10) PRIMARY KEY,
    Nombre NVARCHAR(100),
    Descripcion NVARCHAR(250),
    NumCreditos INT CHECK (NumCreditos < 6),
    IdCarrera NVARCHAR(5),
    FOREIGN KEY (IdCarrera) REFERENCES Carrera(IdCarrera)
);
GO

-- ASIGNACIÓN DE CURSO EN UN CICLO, CON PROFESOR Y AULA
CREATE TABLE Asignacion (
    IdAsignacion NVARCHAR(10) PRIMARY KEY,
    IdCurso NVARCHAR(10),
    IdProfesor NVARCHAR(5),
    IdAula NVARCHAR(3),
    IdCiclo INT,
    Horario NVARCHAR(100),
	IdCarrera NVARCHAR(5),
	FOREIGN KEY (IdCarrera) REFERENCES Carrera(IdCarrera),
    FOREIGN KEY (IdCurso) REFERENCES Curso(IdCurso),
    FOREIGN KEY (IdProfesor) REFERENCES Profesor(IdProfesor),
    FOREIGN KEY (IdAula) REFERENCES Aula(IdAula),
    FOREIGN KEY (IdCiclo) REFERENCES Ciclo(IdCiclo)
);
GO

-- MATRÍCULA
CREATE TABLE Matricula (
    IdMatricula NVARCHAR(20) PRIMARY KEY,
    IdEstudiante NVARCHAR(5),
    FechaMatricula DATE,
    IdCiclo INT,
    FOREIGN KEY (IdEstudiante) REFERENCES Estudiante(IdEstudiante),
    FOREIGN KEY (IdCiclo) REFERENCES Ciclo(IdCiclo)
);
GO

-- DETALLE MATRÍCULA
CREATE TABLE DetalleMatricula (
    IdDetalle NVARCHAR(30) PRIMARY KEY,
    IdMatricula NVARCHAR(20),
    IdAsignacion NVARCHAR(10),
    Estado NVARCHAR(20),
	FechaInscripcion DATE,  -- Fecha en que el estudiante se inscribió en el curso
    FechaRetiro DATE NULL,       -- Fecha en que el estudiante se retiró (si aplica)
    FOREIGN KEY (IdMatricula) REFERENCES Matricula(IdMatricula),
    FOREIGN KEY (IdAsignacion) REFERENCES Asignacion(IdAsignacion)
);
GO


----------Procedimientos Almacenados----------
-- USUARIO:
-- GET ALL
CREATE PROCEDURE sp_Usuario_GetAll
AS
BEGIN
    SELECT * FROM Usuario;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Usuario_GetById @IdUsuario NVARCHAR(20)
AS
BEGIN
    SELECT * FROM Usuario WHERE IdUsuario = @IdUsuario;
END
GO

-- INSERT
CREATE PROCEDURE sp_Usuario_Insert
    @IdUsuario NVARCHAR(20),
    @Correo NVARCHAR(100),
    @Contrasena NVARCHAR(100),
	@TipoUsuario NVARCHAR(20)
AS
BEGIN
    INSERT INTO Usuario (IdUsuario, Correo, Contrasena, TipoUsuario)
    VALUES (@IdUsuario, @Correo, @Contrasena, @TipoUsuario);
END
GO

exec sp_Usuario_Insert 'admin', 'admin@dsw.cibertec.edu.pe', 'admin123', 'Administrador'
go
exec sp_Usuario_GetAll
go

-- UPDATE
CREATE PROCEDURE sp_Usuario_Update
    @IdUsuario NVARCHAR(20),
    @Correo NVARCHAR(100),
    @Contrasena NVARCHAR(100),
	@TipoUsuario NVARCHAR(20)
AS
BEGIN
    UPDATE Usuario
    SET Correo = @Correo,
        Contrasena = @Contrasena,
		TipoUsuario = @TipoUsuario
    WHERE IdUsuario = @IdUsuario;
END
GO

-- DELETE
CREATE PROCEDURE sp_Usuario_Delete
    @IdUsuario NVARCHAR(20)
AS
BEGIN
    DELETE FROM Usuario WHERE IdUsuario = @IdUsuario;
END
GO

--------- CICLO ----------------
--GET ALL
CREATE PROCEDURE sp_Ciclo_GetALL
AS
BEGIN 
	SELECT * FROM Ciclo;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Ciclo_GetById @IdCiclo INT
AS
BEGIN
	SELECT * FROM Ciclo WHERE IdCiclo = @IdCiclo
END
GO

-- INSERT
CREATE OR ALTER PROCEDURE sp_Ciclo_Insert
	@NumCiclo nvarchar(20)
AS
BEGIN
	INSERT INTO Ciclo(NumCiclo)
	VALUES (@NumCiclo)
END
GO

-- UPDATE
CREATE PROCEDURE sp_Ciclo_Update
	@IdCiclo int,
	@NumCiclo NVARCHAR(20)
AS
BEGIN
	UPDATE Ciclo
	SET NumCiclo = @NumCiclo
	WHERE IdCiclo = @IdCiclo;
END
GO

-- DELETE 
CREATE PROCEDURE sp_Ciclo_Delete
	@IdCiclo int
AS
BEGIN
	DELETE FROM Ciclo WHERE IdCiclo = @IdCiclo
END
GO

------- CARRERA ---------
--GET ALL
CREATE PROCEDURE sp_Carrera_GetALL
AS
BEGIN 
	SELECT * FROM Carrera;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Carrera_GetById @IdCarrera NVARCHAR(5)
AS
BEGIN
	SELECT * FROM Carrera WHERE IdCarrera = @IdCarrera
END
GO

-- INSERT
CREATE OR ALTER PROCEDURE sp_Carrera_Insert
	@IdCarrera NVARCHAR(5),
	@Nombre nvarchar(100),
	@Descripcion NVARCHAR(200)
AS
BEGIN
	INSERT INTO Carrera(IdCarrera,Nombre,Descripcion)
	VALUES (@IdCarrera, @Nombre, @Descripcion)
END
GO

-- UPDATE
CREATE PROCEDURE sp_Carrera_Update
	@IdCarrera NVARCHAR(5),
	@Nombre NVARCHAR(100),
	@Descripcion NVARCHAR(200)
AS
BEGIN
	UPDATE Carrera
	SET Nombre = @Nombre,
		Descripcion = @Descripcion
	WHERE IdCarrera = @IdCarrera;
END
GO

-- DELETE 
CREATE PROCEDURE sp_Carrera_Delete
	@IdCarrera NVARCHAR(5)
AS
BEGIN
	DELETE FROM Carrera WHERE IdCarrera = @IdCarrera
END
GO

-------Estudiante-----
-- GET ALL
CREATE PROCEDURE sp_Estudiante_GetAll
AS
BEGIN
set dateformat dmy
    SELECT e.IdEstudiante, e.Nombre, e.Apellido, e.Dni, e.Email, e.Celular, e.Direccion, convert(char(10),e.FechaNacimiento,103) [FechaNacimiento], e.IdCiclo, e.IdUsuario, e.IdCarrera, c.Nombre 'Carrera' from Estudiante e inner join Carrera c on e.IdCarrera = c.IdCarrera;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Estudiante_GetById @IdEstudiante NVARCHAR(5)
AS
BEGIN
    SELECT e.IdEstudiante, e.Nombre, e.Apellido, e.Dni, e.Email, e.Celular, e.Direccion, convert(char(10),e.FechaNacimiento,103) [FechaNacimiento],e.IdCiclo, e.IdUsuario, e.IdCarrera, c.Nombre 'Carrera' from Estudiante e inner join Carrera c on e.IdCarrera = c.IdCarrera
	WHERE IdEstudiante = @IdEstudiante;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UN NUEVO ESTUDIANTE CON USUARIO
CREATE OR ALTER PROCEDURE sp_Estudiante_Insert
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Dni NVARCHAR(8),
    @Email NVARCHAR(100),
    @Celular NVARCHAR(9),
    @Direccion NVARCHAR(150),
    @FechaNacimiento NVARCHAR(10),
    @IdCarrera NVARCHAR(5),
	@IdCiclo int
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
		set dateformat dmy
        DECLARE @NuevoIdEstudiante NVARCHAR(5),
                @NuevoIdUsuario NVARCHAR(20),
                @Correo NVARCHAR(100),
                @Anio NVARCHAR(4) = CAST(YEAR(GETDATE()) AS NVARCHAR),
                @Correlativo INT,
                @Contrasena NVARCHAR(100),
                @TipoUsuario NVARCHAR(20);
	
		-- Convertir la fecha de 'DD/MM/YYYY' a DATE
        SET @FechaNacimiento = CONVERT(DATE, @FechaNacimiento,103); -- Formato británico

        -- Obtener nuevo correlativo
        SELECT @Correlativo = ISNULL(MAX(CAST(IdEstudiante AS INT)), 0) + 1 FROM Estudiante;

        -- Formar IdEstudiante (5 dígitos)
        SET @NuevoIdEstudiante = RIGHT('00000' + CAST(@Correlativo AS NVARCHAR), 5);

        -- Formar IdUsuario (e + año + correlativo)
        SET @NuevoIdUsuario = 'e' + @Anio + @NuevoIdEstudiante;

        -- Formar correo y contraseña
        SET @Correo = @NuevoIdUsuario + '@dsw.edu';
        SET @Contrasena = @NuevoIdUsuario;
        SET @TipoUsuario = 'Estudiante';

        -- Insertar primero en Usuario
        INSERT INTO Usuario (IdUsuario, Correo, Contrasena, TipoUsuario)
        VALUES (@NuevoIdUsuario, @Correo, @Contrasena, @TipoUsuario);

        -- Luego insertar en Estudiante
        INSERT INTO Estudiante (
            IdEstudiante, Nombre, Apellido, Dni, Email, Celular, Direccion,
            FechaNacimiento, IdUsuario, IdCarrera, IdCiclo)
        VALUES (
            @NuevoIdEstudiante, @Nombre, @Apellido, @Dni, @Email, @Celular, @Direccion,
            @FechaNacimiento, @NuevoIdUsuario, @IdCarrera, @IdCiclo);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- UPDATE
CREATE or alter PROCEDURE sp_Estudiante_Update
    @IdEstudiante NVARCHAR(5),
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Dni NVARCHAR(8),
    @Email NVARCHAR(100),
    @Celular NVARCHAR(9),
    @Direccion NVARCHAR(150),
    @FechaNacimiento NVARCHAR(10),
    @IdCarrera NVARCHAR(5),
	@IdCiclo int
AS
BEGIN
	set dateformat dmy
	UPDATE Estudiante	
    SET Nombre = @Nombre,
        Apellido = @Apellido,
        Dni = @Dni,
        Email = @Email,
        Celular = @Celular,
        Direccion = @Direccion,
        FechaNacimiento = CONVERT(DATE, @FechaNacimiento, 103),
        IdCarrera = @IdCarrera,
		IdCiclo = @IdCiclo
    WHERE IdEstudiante = @IdEstudiante;
END
GO

-- DELETE
CREATE OR ALTER PROCEDURE sp_Estudiante_Delete
    @IdEstudiante NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdUsuario NVARCHAR(20);

    -- Obtener el IdUsuario del estudiante a eliminar
    SELECT @IdUsuario = IdUsuario FROM Estudiante WHERE IdEstudiante = @IdEstudiante;

    -- Eliminar el estudiante
    DELETE FROM Estudiante WHERE IdEstudiante = @IdEstudiante;

    -- Eliminar el usuario si existe
    IF @IdUsuario IS NOT NULL
    BEGIN
        DELETE FROM Usuario WHERE IdUsuario = @IdUsuario;
    END
END
GO


-----------PROFESOR--------
-- GET ALL
CREATE PROCEDURE sp_Profesor_GetAll
AS
BEGIN
    SELECT p.IdProfesor, p.Nombre, p.Apellido, p.Dni, p.Email, p.Celular,p.Direccion, convert(char(10),p.FechaContratacion,103)[FechaContratacion], p.IdUsuario, u.Correo FROM Profesor p inner join Usuario u on p.IdUsuario = u.IdUsuario;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Profesor_GetById @IdProfesor NVARCHAR(5)
AS
BEGIN
	SELECT p.IdProfesor, p.Nombre, p.Apellido, p.Dni, p.Email, p.Celular,p.Direccion, convert(char(10),p.FechaContratacion,103)[FechaContratacion], p.IdUsuario, u.Correo FROM Profesor p inner join Usuario u on p.IdUsuario = u.IdUsuario
	WHERE IdProfesor = @IdProfesor;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UN NUEVO PROFESOR CON USUARIO
CREATE OR ALTER PROCEDURE sp_Profesor_Insert
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Dni NVARCHAR(8),
    @Email NVARCHAR(100),
    @Celular NVARCHAR(9),
    @Direccion NVARCHAR(150),
    @FechaContratacion NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
		set dateformat dmy
        DECLARE @NuevoIdProfesor NVARCHAR(5),
                @NuevoIdUsuario NVARCHAR(20),
                @Correo NVARCHAR(100),
                @Anio NVARCHAR(4) = CAST(YEAR(GETDATE()) AS NVARCHAR),
                @Correlativo INT,
                @Contrasena NVARCHAR(100),
                @TipoUsuario NVARCHAR(20);

		-- Convertir la fecha al formato DATE si es necesario
		SET @FechaContratacion = CONVERT(DATE, @FechaContratacion, 103);

		-- Obtener nuevo correlativo
        SELECT @Correlativo = ISNULL(MAX(CAST(IdProfesor AS INT)), 0) + 1 FROM Profesor;

        -- Formar IdProfesor (5 dígitos)
        SET @NuevoIdProfesor = RIGHT('00000' + CAST(@Correlativo AS NVARCHAR), 5);

        -- Formar IdUsuario (p + año + correlativo)
        SET @NuevoIdUsuario = 'p' + @Anio + @NuevoIdProfesor;

        -- Formar correo y contraseña
        SET @Correo = @NuevoIdUsuario + '@dsw.cibertec';
        SET @Contrasena = @NuevoIdUsuario;
        SET @TipoUsuario = 'Profesor';

        -- Insertar primero en Usuario
        INSERT INTO Usuario (IdUsuario, Correo, Contrasena, TipoUsuario)
        VALUES (@NuevoIdUsuario, @Correo, @Contrasena, @TipoUsuario);

        -- Luego insertar en Profesor
        INSERT INTO Profesor (
            IdProfesor, Nombre, Apellido, Dni, Email, Celular, Direccion,
            FechaContratacion, IdUsuario)
        VALUES (
            @NuevoIdProfesor, @Nombre, @Apellido, @Dni, @Email, @Celular, @Direccion,
            @FechaContratacion, @NuevoIdUsuario);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO

-- UPDATE
CREATE PROCEDURE sp_Profesor_Update
    @IdProfesor NVARCHAR(5),
    @Nombre NVARCHAR(100),
    @Apellido NVARCHAR(100),
    @Dni NVARCHAR(8),
    @Email NVARCHAR(100),
    @Celular NVARCHAR(9),
    @Direccion NVARCHAR(150),
    @FechaContratacion NVARCHAR(10)
AS
BEGIN
    UPDATE Profesor
    SET Nombre = @Nombre,
        Apellido = @Apellido,
        Dni = @Dni,
        Email = @Email,
        Celular = @Celular,
        Direccion = @Direccion,
        FechaContratacion = CONVERT(DATE,@FechaContratacion,103)
    WHERE IdProfesor = @IdProfesor;
END
GO

-- DELETE
CREATE PROCEDURE sp_Profesor_Delete @IdProfesor NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdUsuario NVARCHAR(20);

    -- Obtener el IdUsuario del estudiante a eliminar
    SELECT @IdUsuario = IdUsuario FROM Profesor WHERE IdProfesor = @IdProfesor;

    -- Eliminar el estudiante
    DELETE FROM Profesor WHERE IdProfesor = @IdProfesor;

    -- Eliminar el usuario si existe
    IF @IdUsuario IS NOT NULL
    BEGIN
        DELETE FROM Usuario WHERE IdUsuario = @IdUsuario;
    END
END
GO

------------- SEDE ------------
-- GET ALL
CREATE PROCEDURE sp_Sede_GetAll
AS
BEGIN
    SELECT * FROM Sede;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Sede_GetById @IdSede NVARCHAR(5)
AS
BEGIN
    SELECT * FROM Sede WHERE IdSede = @IdSede;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UNA NUEVA SEDE
CREATE OR ALTER PROCEDURE sp_Sede_Insert
    @Nombre NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdSede NVARCHAR(2) = UPPER(LEFT(@Nombre, 2));

    IF EXISTS (SELECT 1 FROM Sede WHERE IdSede = @IdSede)
    BEGIN
        RAISERROR('Ya existe una sede con este identificador.', 16, 1);
        RETURN;
    END

    INSERT INTO Sede (IdSede, Nombre)
    VALUES (@IdSede, @Nombre);
END;
GO

-- DELETE
CREATE PROCEDURE sp_Sede_Delete
    @IdSede NVARCHAR(2)
AS
BEGIN
    DELETE FROM Sede WHERE IdSede = @IdSede;
END
GO

------------- CAMPUS ------------
-- GET ALL
CREATE PROCEDURE sp_Campus_GetAll
AS
BEGIN
    SELECT c.IdCampus, c.Nombre as 'Campus', s.IdSede, s.Nombre as 'Sede' FROM Campus c inner join Sede s on c.IdSede = s.IdSede;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Campus_GetById @IdCampus NVARCHAR(1)
AS
BEGIN
    SELECT c.IdCampus, c.Nombre as 'Campus', s.IdSede, s.Nombre as 'Sede' FROM Campus c inner join Sede s on c.IdSede = s.IdSede WHERE IdCampus = @IdCampus;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UN NUEVO CAMPUS
CREATE OR ALTER PROCEDURE sp_Campus_Insert
    @Nombre NVARCHAR(100),
	@IdSede NVARCHAR(2)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @IdCampus NVARCHAR(1) = UPPER(LEFT(@Nombre, 1));

    IF EXISTS (SELECT 1 FROM Campus WHERE IdCampus = @IdCampus)
    BEGIN
        RAISERROR('Ya existe un campus con este identificador.', 16, 1);
        RETURN;
    END

    INSERT INTO Campus (IdCampus, Nombre, IdSede)
    VALUES (@IdCampus, @Nombre, @IdSede);
END;
GO

-- UPDATE
CREATE PROCEDURE sp_Campus_Update
    @IdCampus NVARCHAR(1),
    @Nombre NVARCHAR(100),
    @IdSede NVARCHAR(2)
AS
BEGIN
    UPDATE Campus
    SET Nombre = @Nombre,
        IdSede = @IdSede
    WHERE IdCampus = @IdCampus;
END
GO

-- DELETE
CREATE PROCEDURE sp_Campus_Delete @IdCampus NVARCHAR(1)
AS
BEGIN
    DELETE FROM Campus WHERE IdCampus = @IdCampus;
END
GO

------------- AULA ------------
-- GET ALL
CREATE PROCEDURE sp_Aula_GetAll
AS
BEGIN
    SELECT a.IdAula, a.Tipo, a.Aforo, s.Nombre 'Sede', c.Nombre 'Campus' FROM Aula a inner join Sede s on a.IdSede = s.IdSede inner join Campus c on a.IdCampus = c.IdCampus;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Aula_GetById @IdAula NVARCHAR(3)
AS
BEGIN
    SELECT a.IdAula, a.Tipo, a.Aforo, a.IdSede, a.IdCampus, s.Nombre 'Sede', c.Nombre 'Campus' FROM Aula a inner join Sede s on a.IdSede = s.IdSede inner join Campus c on a.IdCampus = c.IdCampus WHERE IdAula = @IdAula;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UNA NUEVA AULA
CREATE OR ALTER PROCEDURE sp_Aula_Insert
    @IdAula NVARCHAR(3),
    @IdSede NVARCHAR(2),
    @IdCampus NVARCHAR(1),
    @Aforo INT,
    @Tipo NVARCHAR(50)
AS
BEGIN
    IF @Aforo >= 30
    BEGIN
        RAISERROR('El aforo debe ser menor a 30.', 16, 1);
        RETURN;
    END

    IF @IdAula NOT LIKE '[1-4][0-9][0-9]'
    BEGIN
        RAISERROR('El IdAula debe estar entre 100 y 400.', 16, 1);
        RETURN;
    END

    INSERT INTO Aula (IdAula, IdSede, IdCampus, Aforo, Tipo)
    VALUES (@IdAula, @IdSede, @IdCampus, @Aforo, @Tipo);
END
GO

-- UPDATE
CREATE PROCEDURE sp_Aula_Update
    @IdAula NVARCHAR(3),
    @IdSede NVARCHAR(2),
    @IdCampus NVARCHAR(1),
    @Aforo INT,
    @Tipo NVARCHAR(50)
AS
BEGIN
    UPDATE Aula
    SET IdSede = @IdSede,
        IdCampus = @IdCampus,
        Aforo = @Aforo,
        Tipo = @Tipo
    WHERE IdAula = @IdAula;
END
GO

-- DELETE
CREATE PROCEDURE sp_Aula_Delete @IdAula NVARCHAR(3)
AS
BEGIN
    DELETE FROM Aula WHERE IdAula = @IdAula;
END
GO

----------------- CURSO ----------------
-- GET ALL
CREATE OR ALTER PROCEDURE sp_Curso_GetAll
AS
BEGIN
    SELECT 
        cu.IdCurso, 
        cu.Nombre, 
        cu.Descripcion, 
        cu.NumCreditos, 
        ca.IdCarrera,
        ca.Nombre AS NombreCarrera
    FROM Curso cu
    INNER JOIN Carrera ca ON cu.IdCarrera = ca.IdCarrera;
END

GO

-- GET BY ID
CREATE OR ALTER PROCEDURE sp_Curso_GetById @IdCurso NVARCHAR(10)
AS
BEGIN
    SELECT 
        cu.IdCurso, 
        cu.Nombre, 
        cu.Descripcion, 
        cu.NumCreditos,
        ca.IdCarrera,
        ca.Nombre AS NombreCarrera
    FROM Curso cu 
    INNER JOIN Carrera ca ON cu.IdCarrera = ca.IdCarrera
    WHERE cu.IdCurso = @IdCurso;
END

GO

---- PROCEDIMIENTO PARA REGISTRAR UN NUEVO CURSO
CREATE PROCEDURE sp_Curso_Insert
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250),
    @NumCreditos INT,
    @IdCarrera NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    -- Obtener las primeras 3 letras del nombre del curso en mayúsculas
    DECLARE @Prefijo NVARCHAR(3) = UPPER(LEFT(@Nombre, 3));

    -- Obtener el año actual
    DECLARE @Anio NVARCHAR(4) = CAST(YEAR(GETDATE()) AS NVARCHAR);

    -- Contar cuántos cursos existen con ese prefijo y año
    DECLARE @Correlativo INT = (
        SELECT COUNT(*)
        FROM Curso
        WHERE LEFT(IdCurso, 7) = @Prefijo + @Anio
    ) + 1;

    -- Formatear correlativo a 3 dígitos
    DECLARE @CorrelativoStr NVARCHAR(3) = RIGHT('000' + CAST(@Correlativo AS NVARCHAR), 3);

    -- Construir el nuevo IdCurso
    DECLARE @IdCurso NVARCHAR(10) = @Prefijo + @Anio + @CorrelativoStr;

    -- Insertar el curso
    INSERT INTO Curso (IdCurso, Nombre, Descripcion, NumCreditos, IdCarrera)
    VALUES (@IdCurso, @Nombre, @Descripcion, @NumCreditos, @IdCarrera);
END
GO

-- UPDATE
CREATE OR ALTER PROCEDURE sp_Curso_Update
    @IdCurso NVARCHAR(10),
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250),
    @NumCreditos INT,
    @IdCarrera NVARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Curso WHERE IdCurso = @IdCurso)
    BEGIN
        UPDATE Curso
        SET Nombre = @Nombre,
            Descripcion = @Descripcion,
            NumCreditos = @NumCreditos,
            IdCarrera = @IdCarrera
        WHERE IdCurso = @IdCurso;
    END
    ELSE
    BEGIN
        RAISERROR('El curso con Id %s no existe.', 16, 1, @IdCurso);
    END
END
GO

-- DELETE
CREATE PROCEDURE sp_Curso_Delete @IdCurso NVARCHAR(10)
AS
BEGIN
    DELETE FROM Curso WHERE IdCurso = @IdCurso;
END
GO


------------- Asignacion ------------
-- GET ALL

CREATE OR ALTER PROCEDURE sp_Asignacion_GetAll
AS
BEGIN
    SELECT 
        a.IdAsignacion,
        cu.IdCurso,
        cu.Nombre AS NombreCurso,
        p.IdProfesor,
        p.Nombre AS NombreProfesor,
        p.Apellido AS ApellidoProfesor,
        au.IdAula,
        cm.IdCampus,
        s.IdSede,
        s.Nombre AS NombreSede,
        ci.IdCiclo,
        a.Horario,
        ca.IdCarrera,
        ca.Nombre AS NombreCarrera
    FROM Asignacion a
    INNER JOIN Curso cu ON a.IdCurso = cu.IdCurso
    INNER JOIN Profesor p ON a.IdProfesor = p.IdProfesor
    INNER JOIN Aula au ON a.IdAula = au.IdAula
    INNER JOIN Ciclo ci ON a.IdCiclo = ci.IdCiclo
    INNER JOIN Carrera ca ON a.IdCarrera = ca.IdCarrera
    INNER JOIN Sede s ON au.IdSede = s.IdSede
    INNER JOIN Campus cm ON au.IdCampus = cm.IdCampus;
END
go

-- =============================================
-- PROCEDIMIENTO: OBTENER ASIGNACIÓN POR ID
-- =============================================
CREATE OR ALTER PROCEDURE sp_Asignacion_GetById
    @IdAsignacion NVARCHAR(10)
AS
BEGIN
    SELECT 
        a.IdAsignacion,
        cu.IdCurso,
        cu.Nombre AS NombreCurso,
        p.IdProfesor,
        p.Nombre AS NombreProfesor,
        p.Apellido AS ApellidoProfesor,
        au.IdAula,
        cm.IdCampus,
        s.IdSede,
        s.Nombre AS NombreSede,
        ci.IdCiclo,
        a.Horario,
        ca.IdCarrera,
        ca.Nombre AS NombreCarrera
    FROM Asignacion a
    INNER JOIN Curso cu ON a.IdCurso = cu.IdCurso
    INNER JOIN Profesor p ON a.IdProfesor = p.IdProfesor
    INNER JOIN Aula au ON a.IdAula = au.IdAula
    INNER JOIN Ciclo ci ON a.IdCiclo = ci.IdCiclo
    INNER JOIN Carrera ca ON a.IdCarrera = ca.IdCarrera
    INNER JOIN Sede s ON au.IdSede = s.IdSede
    INNER JOIN Campus cm ON au.IdCampus = cm.IdCampus
    WHERE a.IdAsignacion = @IdAsignacion;
END
go

-- =============================================
-- PROCEDIMIENTO: INSERTAR NUEVA ASIGNACIÓN
-- =============================================
CREATE OR ALTER PROCEDURE sp_Asignacion_Insert
    @IdCurso NVARCHAR(10),
    @IdProfesor NVARCHAR(5),
    @IdAula NVARCHAR(3),
    @IdCiclo INT,
    @Horario NVARCHAR(100),
    @IdCarrera NVARCHAR(5)
AS
BEGIN
    DECLARE @Prefijo NVARCHAR(3) = LEFT(@IdCurso, 3);
    DECLARE @Correlativo INT = 100;
    DECLARE @IdAsignacion NVARCHAR(10);

    WHILE 1 = 1
    BEGIN
        SET @IdAsignacion = @Prefijo + RIGHT('000' + CAST(@Correlativo AS NVARCHAR), 3);
        IF NOT EXISTS (SELECT 1 FROM Asignacion WHERE IdAsignacion = @IdAsignacion)
            BREAK;
        SET @Correlativo += 1;

        IF @Correlativo > 999
        BEGIN
            RAISERROR('Se alcanzó el límite de asignaciones para este curso.', 16, 1);
            RETURN;
        END
    END

    INSERT INTO Asignacion (IdAsignacion, IdCurso, IdProfesor, IdAula, IdCiclo, Horario, IdCarrera)
    VALUES (@IdAsignacion, @IdCurso, @IdProfesor, @IdAula, @IdCiclo, @Horario, @IdCarrera);

    -- ⬇⬇⬇ Agregado para que el controlador reciba el ID generado
    SELECT @IdAsignacion AS IdAsignacion;
END
GO


-- =============================================
-- PROCEDIMIENTO: ACTUALIZAR ASIGNACIÓN
-- =============================================
CREATE OR ALTER PROCEDURE sp_Asignacion_Update
    @IdAsignacion NVARCHAR(10),
    @IdCurso NVARCHAR(10),
    @IdProfesor NVARCHAR(5),
    @IdAula NVARCHAR(3),
    @IdCiclo INT,
    @Horario NVARCHAR(100),
    @IdCarrera NVARCHAR(5)
AS
BEGIN
    UPDATE Asignacion
    SET 
        IdCurso = @IdCurso,
        IdProfesor = @IdProfesor,
        IdAula = @IdAula,
        IdCiclo = @IdCiclo,
        Horario = @Horario,
        IdCarrera = @IdCarrera
    WHERE IdAsignacion = @IdAsignacion;
END
GO

-- =============================================
-- PROCEDIMIENTO: ELIMINAR ASIGNACIÓN
-- =============================================
CREATE OR ALTER PROCEDURE sp_Asignacion_Delete
    @IdAsignacion NVARCHAR(10)
AS
BEGIN
    DELETE FROM Asignacion
    WHERE IdAsignacion = @IdAsignacion;
END
GO

---------------------------- MATRICULA ----------------------------

-- 1) GET ALL
CREATE OR ALTER PROCEDURE sp_Matricula_GetAll
AS
BEGIN
    SELECT 
        m.IdMatricula,
        u.IdUsuario + ' - ' + e.Nombre + ' ' + e.Apellido AS Estudiante,
        CONVERT(CHAR(10), m.FechaMatricula, 103) AS FechaMatricula,
        c.IdCiclo AS Ciclo
    FROM Matricula m
    INNER JOIN Estudiante e ON m.IdEstudiante = e.IdEstudiante
    INNER JOIN Ciclo c      ON m.IdCiclo    = c.IdCiclo
    INNER JOIN Usuario u    ON e.IdUsuario   = u.IdUsuario;
END
GO

-- 2) GET BY ID
CREATE OR ALTER PROCEDURE sp_Matricula_GetById
    @IdMatricula NVARCHAR(20)
AS
BEGIN
    SELECT 
        m.IdMatricula,
        e.IdEstudiante, 
        e.Nombre + ' ' + e.Apellido AS NombreEstudiante, 
        CONVERT(CHAR(10), m.FechaMatricula, 103) AS FechaMatricula,
        c.IdCiclo AS Ciclo
    FROM Matricula m
    INNER JOIN Estudiante e ON m.IdEstudiante = e.IdEstudiante
    INNER JOIN Ciclo c ON m.IdCiclo = c.IdCiclo
    WHERE m.IdMatricula = @IdMatricula;
END
GO



-- 3) INSERT (ahora devuelve el nuevo IdMatricula)
CREATE OR ALTER PROCEDURE sp_Matricula_Insert
    @IdEstudiante NVARCHAR(5),
    @IdCiclo      INT
AS
BEGIN
    SET DATEFORMAT dmy;

    DECLARE 
        @Prefijo      NVARCHAR(10) = LEFT(@IdEstudiante, 5) + CAST(@IdCiclo AS NVARCHAR),
        @Correlativo  INT            = 1,
        @IdMatricula  NVARCHAR(20);

    WHILE 1 = 1
    BEGIN
        SET @IdMatricula = @Prefijo + RIGHT('00' + CAST(@Correlativo AS NVARCHAR), 2);
        IF NOT EXISTS (SELECT 1 FROM Matricula WHERE IdMatricula = @IdMatricula)
            BREAK;
        SET @Correlativo += 1;
    END

    INSERT INTO Matricula (IdMatricula, IdEstudiante, FechaMatricula, IdCiclo)
    VALUES (@IdMatricula, @IdEstudiante, GETDATE(), @IdCiclo);

    -- Devuelve el Id recién generado
    SELECT @IdMatricula AS NewIdMatricula;
END
GO

-- 4) UPDATE
CREATE OR ALTER PROCEDURE sp_Matricula_Update
    @IdMatricula  NVARCHAR(20),
    @IdEstudiante NVARCHAR(5),
    @IdCiclo      INT
AS
BEGIN
    SET DATEFORMAT dmy;

    UPDATE Matricula
    SET 
        IdEstudiante  = @IdEstudiante,
        FechaMatricula= GETDATE(),
        IdCiclo       = @IdCiclo
    WHERE IdMatricula = @IdMatricula;
END
GO

-- 5) DELETE
CREATE OR ALTER PROCEDURE sp_Matricula_Delete
    @IdMatricula NVARCHAR(20)
AS
BEGIN
    DELETE FROM Matricula
    WHERE IdMatricula = @IdMatricula;
END
GO


-------------- DETALLE MATRICULA ---------
-- GET ALL
-- =============================================
-- 2. PROCEDIMIENTO: Obtener todos los detalles
-- =============================================
CREATE OR ALTER PROCEDURE sp_DetalleMatricula_GetAll
AS
BEGIN
    SELECT 
        M.IdMatricula,
        DM.IdDetalle,
        A.IdAsignacion,
        A.Horario,
        C.Nombre AS NombreCurso,
        C.NumCreditos,
        A.IdAula,
        cm.IdCampus,
        s.Nombre AS NombreSede,
        DM.FechaInscripcion,
        DM.Estado,
        DM.FechaRetiro
    FROM DetalleMatricula DM
    INNER JOIN Matricula M ON DM.IdMatricula = M.IdMatricula
    INNER JOIN Asignacion A ON DM.IdAsignacion = A.IdAsignacion
    INNER JOIN Curso C ON A.IdCurso = C.IdCurso
    INNER JOIN Aula aa ON A.IdAula = aa.IdAula
    INNER JOIN Campus cm ON aa.IdCampus = cm.IdCampus
    INNER JOIN Sede s ON cm.IdSede = s.IdSede
    ORDER BY M.IdMatricula, DM.IdDetalle;
END
GO


-- =============================================
-- 3. PROCEDIMIENTO: Obtener detalle por ID
-- =============================================
CREATE OR ALTER PROCEDURE sp_DetalleMatricula_GetById
    @IdDetalle NVARCHAR(30)
AS
BEGIN
    SELECT 
        M.IdMatricula,
        DM.IdDetalle,
        A.IdAsignacion,
        A.Horario,
        C.Nombre AS NombreCurso,
        C.NumCreditos,
        A.IdAula,
        cm.IdCampus,
        s.Nombre AS NombreSede,
        DM.FechaInscripcion,
        DM.Estado,
        DM.FechaRetiro
    FROM DetalleMatricula DM
    INNER JOIN Matricula M ON DM.IdMatricula = M.IdMatricula
    INNER JOIN Asignacion A ON DM.IdAsignacion = A.IdAsignacion
    INNER JOIN Curso C ON A.IdCurso = C.IdCurso
    INNER JOIN Aula aa ON A.IdAula = aa.IdAula
    INNER JOIN Campus cm ON aa.IdCampus = cm.IdCampus
    INNER JOIN Sede s ON cm.IdSede = s.IdSede
    WHERE DM.IdDetalle = @IdDetalle;
END
GO


-- =============================================
-- 4. PROCEDIMIENTO: Insertar nuevo detalle
-- =============================================
CREATE OR ALTER PROCEDURE sp_DetalleMatricula_Insert
    @IdMatricula NVARCHAR(20),
    @IdAsignacion NVARCHAR(10)
AS
BEGIN
    SET DATEFORMAT DMY;

    DECLARE 
        @Prefijo NVARCHAR(30) = @IdMatricula + @IdAsignacion,
        @Correlativo INT = 1,
        @IdDetalle NVARCHAR(30),
        @Estado NVARCHAR(20) = 'Registrado al Curso';

    -- Validación por duplicado
    IF EXISTS (SELECT 1 FROM DetalleMatricula WHERE IdMatricula = @IdMatricula AND IdAsignacion = @IdAsignacion)
    BEGIN
        RAISERROR('Ya existe esta asignación en la matrícula.', 16, 1);
        RETURN;
    END

    WHILE 1 = 1
    BEGIN
        SET @IdDetalle = @Prefijo + RIGHT('000' + CAST(@Correlativo AS NVARCHAR), 4);
        IF NOT EXISTS (SELECT 1 FROM DetalleMatricula WHERE IdDetalle = @IdDetalle)
            BREAK;
        SET @Correlativo += 1;

        IF @Correlativo > 999
        BEGIN
            RAISERROR('Se alcanzó el límite de detalles por matrícula y asignación.', 16, 1);
            RETURN;
        END
    END

    INSERT INTO DetalleMatricula (IdDetalle, IdMatricula, IdAsignacion, Estado, FechaInscripcion)
    VALUES (@IdDetalle, @IdMatricula, @IdAsignacion, @Estado, GETDATE());
END
GO

-- =============================================
-- 5. PROCEDIMIENTO: Actualizar detalle
-- =============================================
CREATE OR ALTER PROCEDURE sp_DetalleMatricula_Update
    @IdDetalle NVARCHAR(30),
    @IdMatricula NVARCHAR(20),
    @IdAsignacion NVARCHAR(10)
AS
BEGIN
    SET DATEFORMAT DMY;

    UPDATE DetalleMatricula
    SET IdMatricula = @IdMatricula,
        IdAsignacion = @IdAsignacion
    WHERE IdDetalle = @IdDetalle;
END
GO

-- =============================================
-- 6. PROCEDIMIENTO: Retirar curso (borrado lógico)
-- =============================================
CREATE OR ALTER PROCEDURE sp_DetalleMatricula_Delete
    @IdDetalle NVARCHAR(30)
AS
BEGIN
    SET DATEFORMAT DMY;

    UPDATE DetalleMatricula
    SET Estado = 'Retirado del Curso',
        FechaRetiro = GETDATE()
    WHERE IdDetalle = @IdDetalle;
END
GO

-- =============================================
-- 7. PROCEDIMIENTO: Login de usuario
-- =============================================
CREATE OR ALTER PROCEDURE sp_LoginUsuario
    @Usuario NVARCHAR(100), -- Puede ser ID o correo
    @Contrasena NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdUsuario, Correo, Contrasena, TipoUsuario
    FROM Usuario
    WHERE (IdUsuario = @Usuario OR Correo = @Usuario)
      AND Contrasena = @Contrasena;
END
GO



-- DATOS CARGADOS

-- INSERT CICLOS
	EXEC sp_Ciclo_Insert 'Ciclo 1';
	EXEC sp_Ciclo_Insert 'Ciclo 2';
	EXEC sp_Ciclo_Insert 'Ciclo 3';
	EXEC sp_Ciclo_Insert 'Ciclo 4';
	EXEC sp_Ciclo_Insert 'Ciclo 5';
	EXEC sp_Ciclo_Insert 'Ciclo 6';

-- INSERT CARRERAS
	EXEC sp_Carrera_Insert 'SIS', 'Sistemas', 'Carrera de Ingeniería de Sistemas';
	EXEC sp_Carrera_Insert 'ADM', 'Administración', 'Carrera de Administración de Empresas';
	EXEC sp_Carrera_Insert 'CON', 'Contabilidad', 'Carrera de Contabilidad';
	EXEC sp_Carrera_Insert 'DIS', 'Diseño', 'Carrera de Diseño Gráfico';
	EXEC sp_Carrera_Insert 'NEG', 'Negocios', 'Carrera de Negocios Internacionales';
	EXEC sp_Carrera_Insert 'MAR', 'Marketing', 'Carrera de Marketing';
	EXEC sp_Carrera_Insert 'IND', 'Industrial', 'Ingeniería Industrial';
	EXEC sp_Carrera_Insert 'CIV', 'Civil', 'Ingeniería Civil';
	EXEC sp_Carrera_Insert 'ELE', 'Electrónica', 'Ingeniería Electrónica';
	EXEC sp_Carrera_Insert 'ENF', 'Enfermería', 'Carrera de Enfermería';
	EXEC sp_Carrera_Insert 'DER', 'Derecho', 'Carrera de Derecho';
	EXEC sp_Carrera_Insert 'GEN', 'Generales', 'Cursos comunes';

	GO

-- INSERT ESTUDIANTES
	EXEC sp_Estudiante_Insert 'Carlos', 'García', '23456789', 'carlos.garcia@email.com', '945612378', 'Av. Arequipa 456', '18/09/1999', 'SIS', 1;
	EXEC sp_Estudiante_Insert 'Lucía', 'Martínez', '98765432', 'lucia.martinez@email.com', '912398765', 'Calle Los Girasoles 123', '25/12/2002', 'ADM', 2;
	EXEC sp_Estudiante_Insert 'Pedro', 'Rodríguez', '34567890', 'pedro.rodriguez@email.com', '923456198', 'Jr. Unión 789', '05/06/2000', 'CON', 3;
	EXEC sp_Estudiante_Insert 'Sofía', 'Hernández', '45678901', 'sofia.hernandez@email.com', '934219876', 'Av. Javier Prado 234', '10/03/2001', 'SIS', 1;
	EXEC sp_Estudiante_Insert 'Mateo', 'Díaz', '56789012', 'mateo.diaz@email.com', '945687432', 'Calle Las Begonias 567', '28/02/1998', 'ADM', 2;
	EXEC sp_Estudiante_Insert 'Valeria', 'González', '67890123', 'valeria.gonzalez@email.com', '912765489', 'Av. Benavides 890', '15/08/2003', 'CON', 3;
	EXEC sp_Estudiante_Insert 'Sebastián', 'Sánchez', '78901234', 'sebastian.sanchez@email.com', '923498761', 'Jr. Manuel Villavicencio 345', '02/11/1997', 'SIS', 1;
	EXEC sp_Estudiante_Insert 'Juliana', 'Torres', '89012345', 'juliana.torres@email.com', '934567294', 'Av. República de Panamá 678', '20/05/2002', 'ADM', 2;
	EXEC sp_Estudiante_Insert 'Daniel', 'Flores', '90123456', 'daniel.flores@email.com', '945613579', 'Calle Los Rosales 901', '12/01/1999', 'CON', 3;
	EXEC sp_Estudiante_Insert 'Gabriela', 'Ríos', '12349876', 'gabriela.rios@email.com', '912340987', 'Av. Angamos 234', '08/09/2000', 'SIS', 1;
	EXEC sp_Estudiante_Insert 'Alejandro', 'Pérez', '23450123', 'alejandro.perez@email.com', '923417689', 'Jr. Manuel Segura 456', '04/07/2001', 'ADM', 2;
	EXEC sp_Estudiante_Insert 'Valentina', 'Morales', '34561234', 'valentina.morales@email.com', '934219853', 'Calle Los Tulipanes 789', '22/10/1998', 'CON', 3;
	EXEC sp_Estudiante_Insert 'Santiago', 'Castillo', '45672345', 'santiago.castillo@email.com', '945698712', 'Av. Guardia Civil 123', '18/04/2003', 'SIS', 1;
	EXEC sp_Estudiante_Insert 'Daniela', 'Cruz', '56783456', 'daniela.cruz@email.com', '912376549', 'Jr. Manuel Cuadros 456', '06/02/2002', 'ADM', 2;
	EXEC sp_Estudiante_Insert 'Cristian', 'Lazo', '67894567', 'cristian.lazo@email.com', '923498321', 'Av. Salaverry 789', '14/06/1997', 'CON', 3;
	GO

-- INSERT PROFESORES
	EXEC sp_Profesor_Insert 'Elena', 'Vega', '99887766', 'elena.vega@cibertec.com', '934212121', 'Av. Canadá 456', '05/03/2018';
	EXEC sp_Profesor_Insert 'Fernando', 'Cruz', '11224455', 'fernando.cruz@cibertec.com', '945656565', 'Calle Los Cedros 123', '02/09/2019';
	EXEC sp_Profesor_Insert 'Rosa', 'Pérez', '22334455', 'rosa.perez@cibertec.com', '912131415', 'Jr. Manuel Olguín 789', '10/06/2020';
	EXEC sp_Profesor_Insert 'Hugo', 'Sánchez', '33445566', 'hugo.sanchez@cibertec.com', '923254647', 'Av. República Dominicana 234', '08/04/2017';
	EXEC sp_Profesor_Insert 'Lucía', 'Gutiérrez', '44556677', 'lucia.gutierrez@cibertec.com', '934589091', 'Calle Las Palmeras 567', '04/01/2019';
	EXEC sp_Profesor_Insert 'Julio', 'Rivera', '55667788', 'julio.rivera@cibertec.com', '945635353', 'Av. Javier Prado Este 890', '28/08/2016';
	EXEC sp_Profesor_Insert 'María José', 'López', '66778899', 'mariajose.lopez@cibertec.com', '912756453', 'Jr. Los Sauces 345', '15/10/2018';
	EXEC sp_Profesor_Insert 'Alejandro', 'Martínez', '77889900', 'alejandro.martinez@cibertec.com', '923498098', 'Av. Tomás Marsano 678', '20/05/2015';	
	GO

-- INSERT CURSOS

	EXEC sp_Curso_Insert 'Fisica Básica', 'Curso introductorio de física.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Quimica General', 'Fundamentos de química.', 3, 'SIS';
	EXEC sp_Curso_Insert 'Biología Celular', 'Estudio de la biología celular.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Estadística I', 'Introducción a la estadística.', 3, 'ADM';
	EXEC sp_Curso_Insert 'Microeconomía', 'Principios de microeconomía.', 4, 'CON';
	EXEC sp_Curso_Insert 'Macroeconomía', 'Principios de macroeconomía.', 4, 'CON';
	EXEC sp_Curso_Insert 'Contabilidad II', 'Contabilidad avanzada.', 4, 'CON';
	EXEC sp_Curso_Insert 'Derecho Laboral', 'Fundamentos del derecho laboral.', 3, 'DER';
	EXEC sp_Curso_Insert 'Matemática Financiera', 'Aplicaciones financieras de la matemática.', 4, 'ADM';
	EXEC sp_Curso_Insert 'Investigación de Operaciones', 'Introducción a la investigación de operaciones.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Sistemas de Información', 'Fundamentos de los sistemas de información.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Base de Datos', 'Diseño y administración de bases de datos.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Redes de Computadoras', 'Fundamentos de las redes de computadoras.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Programación Avanzada', 'Técnicas avanzadas de programación.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Inteligencia Artificial', 'Introducción a la inteligencia artificial.', 4, 'SIS';
	EXEC sp_Curso_Insert 'Etica Profesional', 'Ética aplicada a la profesión.', 2, 'GEN';
	EXEC sp_Curso_Insert 'Trabajo en Equipo', 'Desarrollo de habilidades para el trabajo en equipo.', 2, 'GEN';
	EXEC sp_Curso_Insert 'Comunicación Efectiva', 'Técnicas para la comunicación efectiva.', 2, 'GEN';
	EXEC sp_Curso_Insert 'Liderazgo', 'Desarrollo de habilidades de liderazgo.', 2, 'GEN';
	EXEC sp_Curso_Insert 'Gestión de Proyectos', 'Fundamentos de la gestión de proyectos.', 4, 'ADM';
	GO

-- INSERT SEDES
	EXEC sp_Sede_Insert 'TRUJILLO';
	EXEC sp_Sede_Insert 'LIMA';
	EXEC sp_Sede_Insert 'CUSCO';
	EXEC sp_Sede_Insert 'AREQUIPA';
	EXEC sp_Sede_Insert 'CHICLAYO';
	GO

-- INSERT CAMPUS
	EXEC sp_Campus_Insert 'Tecnología', 'TR';  
	EXEC sp_Campus_Insert 'Negocios', 'LI';  
	EXEC sp_Campus_Insert 'Ingeniería', 'CU';  
	EXEC sp_Campus_Insert 'Salud', 'AR';   
	EXEC sp_Campus_Insert 'Arte', 'CH';        
    GO 


-- INSERT MATRICULAS
	EXEC sp_Matricula_Insert '00003', 3;
	EXEC sp_Matricula_Insert '00004', 4;
	EXEC sp_Matricula_Insert '00005', 5;
	EXEC sp_Matricula_Insert '00006', 6;
	EXEC sp_Matricula_Insert '00007', 1;
	EXEC sp_Matricula_Insert '00008', 2;
	EXEC sp_Matricula_Insert '00009', 3;
	EXEC sp_Matricula_Insert '00010', 4;
	EXEC sp_Matricula_Insert '00011', 5;
	EXEC sp_Matricula_Insert '00012', 6;
	EXEC sp_Matricula_Insert '00013', 1;
	EXEC sp_Matricula_Insert '00014', 2;
	EXEC sp_Matricula_Insert '00015', 3;
	GO

-- INSERT AULAS 
	EXEC sp_Aula_Insert '104', 'TR', 'T', 22, 'Laboratorio';
	EXEC sp_Aula_Insert '105', 'LI', 'N', 28, 'Teoría';
	EXEC sp_Aula_Insert '106', 'CU', 'I', 19, 'Auditorio';
	EXEC sp_Aula_Insert '107', 'TR', 'T', 21, 'Laboratorio';
	EXEC sp_Aula_Insert '108', 'LI', 'N', 26, 'Teoría';
	EXEC sp_Aula_Insert '109', 'CU', 'I', 17, 'Auditorio';
	EXEC sp_Aula_Insert '110', 'TR', 'T', 24, 'Laboratorio';
	EXEC sp_Aula_Insert '111', 'LI', 'N', 29, 'Teoría';
	EXEC sp_Aula_Insert '112', 'CU', 'I', 16, 'Auditorio';
	EXEC sp_Aula_Insert '113', 'TR', 'T', 23, 'Laboratorio';
	EXEC sp_Aula_Insert '114', 'LI', 'N', 27, 'Teoría';
	EXEC sp_Aula_Insert '115', 'CU', 'I', 18, 'Auditorio';
	EXEC sp_Aula_Insert '116', 'TR', 'T', 20, 'Laboratorio';
	EXEC sp_Aula_Insert '117', 'LI', 'N', 25, 'Teoría';
	EXEC sp_Aula_Insert '118', 'CU', 'I', 15, 'Auditorio';
	EXEC sp_Aula_Insert '119', 'TR', 'T', 29, 'Laboratorio';
	EXEC sp_Aula_Insert '120', 'LI', 'N', 22, 'Teoría';
	EXEC sp_Aula_Insert '121', 'CU', 'I', 14, 'Auditorio';
	EXEC sp_Aula_Insert '122', 'TR', 'T', 26, 'Laboratorio';
	EXEC sp_Aula_Insert '123', 'LI', 'N', 24, 'Teoría';
	EXEC sp_Aula_Insert '124', 'CU', 'I', 13, 'Auditorio';
	EXEC sp_Aula_Insert '125', 'TR', 'T', 28, 'Laboratorio';
	EXEC sp_Aula_Insert '126', 'LI', 'N', 21, 'Teoría';
	EXEC sp_Aula_Insert '127', 'CU', 'I', 12, 'Auditorio';
	EXEC sp_Aula_Insert '128', 'TR', 'T', 29, 'Laboratorio';
	EXEC sp_Aula_Insert '129', 'LI', 'N', 23, 'Teoría';
	EXEC sp_Aula_Insert '130', 'CU', 'I', 11, 'Auditorio';
	GO
	
-- INSERT ASIGNACIONES
	EXEC sp_Asignacion_Insert 'FIS2025001', '00007', '108', 1, 'Martes 2pm-4pm', 'SIS';
	EXEC sp_Asignacion_Insert 'QUI2025001', '00008', '109', 2, 'Miércoles 10am-12pm', 'SIS';
	EXEC sp_Asignacion_Insert 'BIO2025001', '00004', '110', 3, 'Jueves 2pm-4pm', 'SIS';
	EXEC sp_Asignacion_Insert 'EST2025001', '00001', '111', 4, 'Viernes 10am-12pm', 'ADM';
	EXEC sp_Asignacion_Insert 'MIC2025001', '00002', '112', 5, 'Lunes 2pm-4pm', 'CON';
	EXEC sp_Asignacion_Insert 'MAC2025001', '00004', '113', 6, 'Martes 10am-12pm', 'CON';
	EXEC sp_Asignacion_Insert 'CON2025001', '00002', '114', 1, 'Miércoles 2pm-4pm', 'CON';
	EXEC sp_Asignacion_Insert 'DER2025001', '00003', '115', 2, 'Jueves 10am-12pm', 'DER';
	EXEC sp_Asignacion_Insert 'MAT2025001', '00005', '116', 3, 'Viernes 2pm-4pm', 'ADM';
	EXEC sp_Asignacion_Insert 'INV2025001', '00006', '117', 4, 'Lunes 10am-12pm', 'SIS';
	EXEC sp_Asignacion_Insert 'SIS2025001', '00003', '118', 5, 'Martes 2pm-4pm', 'SIS';
	EXEC sp_Asignacion_Insert 'BAS2025001', '00007', '119', 6, 'Miércoles 10am-12pm', 'SIS';
	EXEC sp_Asignacion_Insert 'RED2025001', '00007', '120', 1, 'Jueves 2pm-4pm', 'SIS';
	EXEC sp_Asignacion_Insert 'PRO2025001', '00006', '121', 2, 'Viernes 10am-12pm', 'SIS';
	EXEC sp_Asignacion_Insert 'INT2025001', '00002', '122', 3, 'Viernes 2pm-4pm', 'SIS';
	EXEC sp_Asignacion_Insert 'ETI2025001', '00004', '123', 4, 'Lunes 10am-12pm', 'GEN';
	EXEC sp_Asignacion_Insert 'TRA2025001', '00007', '124', 5, 'Martes 2pm-4pm', 'GEN';
	EXEC sp_Asignacion_Insert 'COM2025001', '00008', '125', 6, 'Miércoles 10am-12pm', 'GEN';
	GO
-- INSERT DETALLE DE MATRICULA 
	EXEC sp_DetalleMatricula_Insert '00003301', 'BAS100';
	EXEC sp_DetalleMatricula_Insert '00004401', 'BIO100';
	EXEC sp_DetalleMatricula_Insert '00005501', 'COM100';
	EXEC sp_DetalleMatricula_Insert '00006601', 'CON100';
	EXEC sp_DetalleMatricula_Insert '00007101', 'DER100';
	EXEC sp_DetalleMatricula_Insert '00008201', 'EST100';
	EXEC sp_DetalleMatricula_Insert '00009301', 'ETI100';
	EXEC sp_DetalleMatricula_Insert '00010401', 'FIS100';
	EXEC sp_DetalleMatricula_Insert '00010401', 'BIO100';
	EXEC sp_DetalleMatricula_Insert '00003301', 'CON100';
	EXEC sp_DetalleMatricula_Insert '00004401', 'BAS100';
	EXEC sp_DetalleMatricula_Insert '00005501', 'FIS100';
	EXEC sp_DetalleMatricula_Insert '00004401', 'EST100';
	GO	 
	SELECT * FROM   Asignacion
	SELECT * FROM   Aula
	SELECT * FROM   Campus
    SELECT * FROM   Carrera
	SELECT * FROM   Ciclo
	SELECT * FROM   Curso
	SELECT * FROM   Estudiante	
	SELECT * FROM   Matricula 
	SELECT * FROM   Profesor
	SELECT * FROM   Sede
	SELECT * FROM   Usuario
	SELECT * FROM   DetalleMatricula
