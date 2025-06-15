USE MASTER
GO
-- ELIMINAR Y CREAR BASE DE DATOS
IF DB_ID('ProyectoDSW') IS NOT NULL
    DROP DATABASE ProyectoDSW;
GO

CREATE DATABASE ProyectoDSW;
GO

USE ProyectoDSW;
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
    SELECT a.IdAula, a.Tipo, a.Aforo, s.Nombre 'Sede', c.Nombre 'Campus' FROM Aula a inner join Sede s on a.IdSede = s.IdSede inner join Campus c on a.IdCampus = c.IdCampus WHERE IdAula = @IdAula;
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
CREATE PROCEDURE sp_Curso_GetAll
AS
BEGIN
    SELECT cu.IdCurso, cu.Nombre, cu.Descripcion, cu.NumCreditos, ca.Nombre 'CarreraProfesional'  FROM Curso cu inner join Carrera ca on cu.IdCarrera = cu.IdCurso;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Curso_GetById @IdCurso NVARCHAR(10)
AS
BEGIN
    SELECT cu.IdCurso, cu.Nombre, cu.Descripcion, cu.NumCreditos, ca.Nombre 'CarreraProfesional'  FROM Curso cu inner join Carrera ca on cu.IdCarrera = cu.IdCurso  WHERE IdCurso = @IdCurso;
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
CREATE PROCEDURE sp_Curso_Update
    @IdCurso NVARCHAR(10),
    @Nombre NVARCHAR(100),
    @Descripcion NVARCHAR(250),
    @NumCreditos INT,
    @IdCarrera NVARCHAR(5)
AS
BEGIN
    UPDATE Curso
    SET Nombre = @Nombre,
        Descripcion = @Descripcion,
        NumCreditos = @NumCreditos,
        IdCarrera = @IdCarrera
    WHERE IdCurso = @IdCurso;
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
CREATE PROCEDURE sp_Asignacion_GetAll
AS
BEGIN
    SELECT a.IdAsignacion, cu.IdCurso + ' - ' + cu.Nombre as 'Curso', p.Nombre + ' ' + p.Apellido as 'Profesor',
	cm.IdCampus+au.IdAula + ' Sede: ' + s.Nombre as 'Aula', ci.IdCiclo 'Ciclo', a.Horario, ca.Nombre 'Carrera'
	FROM Asignacion a inner join Curso cu on a.IdCurso = cu.IdCurso inner join Profesor p on a.IdProfesor = p.IdProfesor inner join Aula au on
	a.IdAula = au.IdAula inner join ciclo ci on a.IdCiclo = ci.IdCiclo inner join Carrera ca on a.IdCarrera = ca.IdCarrera inner join Sede s on 
	au.IdSede = s.IdSede inner join Campus cm on au.IdCampus = cm.IdCampus;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Asignacion_GetById @IdAsignacion NVARCHAR(10)
AS
BEGIN
	SELECT a.IdAsignacion, cu.IdCurso + ' - ' + cu.Nombre as 'Curso', p.Nombre + ' ' + p.Apellido as 'Profesor',
	cm.IdCampus+au.IdAula + ' Sede: ' + s.Nombre as 'Aula', ci.IdCiclo 'Ciclo', a.Horario, ca.Nombre 'Carrera'
	FROM Asignacion a inner join Curso cu on a.IdCurso = cu.IdCurso inner join Profesor p on a.IdProfesor = p.IdProfesor inner join Aula au on
	a.IdAula = au.IdAula inner join ciclo ci on a.IdCiclo = ci.IdCiclo inner join Carrera ca on a.IdCarrera = ca.IdCarrera inner join Sede s on 
	au.IdSede = s.IdSede inner join Campus cm on au.IdCampus = cm.IdCampus WHERE IdAsignacion = @IdAsignacion;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UN NUEVO Asignacion
CREATE OR ALTER PROCEDURE sp_Asignacion_Insert
    @IdCurso NVARCHAR(10),
    @IdProfesor NVARCHAR(5),
    @IdAula NVARCHAR(3),
    @IdCiclo INT,
    @Horario NVARCHAR(100),
	@IdCarrera NVARCHAR(5)
AS
BEGIN
    DECLARE @Prefijo NVARCHAR(3) = LEFT(@IdCurso, 3),
            @Correlativo INT = 100,
            @IdAsignacion NVARCHAR(10);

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
END
GO

-- UPDATE
CREATE PROCEDURE sp_Asignacion_Update
    @IdAsignacion NVARCHAR(10),
    @IdCurso NVARCHAR(10),
    @IdProfesor NVARCHAR(5),
    @IdAula NVARCHAR(3),
    @IdCiclo INT,
    @Horario NVARCHAR(100)
AS
BEGIN
    UPDATE Asignacion
    SET IdCurso = @IdCurso,
        IdProfesor = @IdProfesor,
        IdAula = @IdAula,
        IdCiclo = @IdCiclo,
        Horario = @Horario
    WHERE IdAsignacion = @IdAsignacion;
END
GO

-- DELETE
CREATE PROCEDURE sp_Asignacion_Delete @IdAsignacion NVARCHAR(10)
AS
BEGIN
    DELETE FROM Asignacion WHERE IdAsignacion = @IdAsignacion;
END
GO

-------------- MATRICULA--------------
-- GET ALL
CREATE PROCEDURE sp_Matricula_GetAll
AS
BEGIN
    SELECT m.IdMatricula, u.IdUsuario + ' - ' + e.Nombre + ' ' + e.Apellido as 'Estudiante', convert(char(10),m.FechaMatricula,103) [FechaMatricula],
	c.IdCiclo as 'Ciclo' FROM Matricula m inner join Estudiante e on m.IdEstudiante = e.IdEstudiante inner join Ciclo c on m.IdCiclo = c.IdCiclo
	inner join Usuario u on e.IdUsuario = u.IdUsuario;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_Matricula_GetById @IdMatricula NVARCHAR(20)
AS
BEGIN
    SELECT m.IdMatricula, u.IdUsuario + ' - ' + e.Nombre + ' ' + e.Apellido as 'Estudiante', convert(char(10),m.FechaMatricula,103) [FechaMatricula],
	c.IdCiclo as 'Ciclo' FROM Matricula m inner join Estudiante e on m.IdEstudiante = e.IdEstudiante inner join Ciclo c on m.IdCiclo = c.IdCiclo
	inner join Usuario u on e.IdUsuario = u.IdUsuario WHERE IdMatricula = @IdMatricula;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UNA NUEVA MATRICULA
CREATE OR ALTER PROCEDURE sp_Matricula_Insert
    @IdEstudiante NVARCHAR(5),
    @IdCiclo INT
AS
BEGIN
set dateformat dmy
    DECLARE @Prefijo NVARCHAR(10) = LEFT(@IdEstudiante, 5) + CAST(@IdCiclo AS NVARCHAR),
            @Correlativo INT = 1,
            @IdMatricula NVARCHAR(20);

    WHILE 1 = 1
    BEGIN
        SET @IdMatricula = @Prefijo + RIGHT('00' + CAST(@Correlativo AS NVARCHAR), 2);
        IF NOT EXISTS (SELECT 1 FROM Matricula WHERE IdMatricula = @IdMatricula)
            BREAK;
        SET @Correlativo += 1;
        IF @Correlativo > 99
        BEGIN
            RAISERROR('Se alcanzó el límite de matrículas para este estudiante en este ciclo.', 16, 1);
            RETURN;
        END
    END

    INSERT INTO Matricula (IdMatricula, IdEstudiante, FechaMatricula, IdCiclo)
    VALUES (@IdMatricula, @IdEstudiante, GETDATE(), @IdCiclo);
END
GO

-- UPDATE
CREATE PROCEDURE sp_Matricula_Update
    @IdMatricula NVARCHAR(20),
    @IdEstudiante NVARCHAR(5),
    @IdCiclo INT
AS
BEGIN
set dateformat dmy
    UPDATE Matricula
    SET IdEstudiante = @IdEstudiante,
        FechaMatricula = GETDATE(),
        IdCiclo = @IdCiclo
    WHERE IdMatricula = @IdMatricula;
END
GO

-- DELETE
CREATE PROCEDURE sp_Matricula_Delete @IdMatricula NVARCHAR(20)
AS
BEGIN
    DELETE FROM Matricula WHERE IdMatricula = @IdMatricula;
END
GO

-------------- DETALLE MATRICULA ---------
-- GET ALL
CREATE PROCEDURE sp_DetalleMatricula_GetAll
AS
BEGIN
	SELECT M.IdMatricula 'N° Matricula', DM.IdDetalle 'DetalleMatricula', C.Nombre 'Curso',cm.IdCampus+A.IdAula + ' Sede: ' + s.Nombre as 'Aula',
	A.Horario, C.NumCreditos, DM.FechaInscripcion, DM.Estado,
	CASE 
        WHEN DM.Estado = 'Retirado del Curso' THEN DM.FechaRetiro
        ELSE NULL
    END AS 'FechaRetiro'
	FROM DetalleMatricula DM INNER JOIN Matricula M ON DM.IdMatricula = M.IdMatricula INNER JOIN Asignacion A ON 
	DM.IdAsignacion = A.IdAsignacion INNER JOIN Curso C ON A.IdCurso = C.IdCurso INNER JOIN Aula aa ON A.IdAula = aa.IdAula INNER JOIN Campus cm ON 
	aa.IdCampus = cm.IdCampus INNER JOIN Sede s ON cm.IdSede = s.IdSede ORDER BY M.IdMatricula, DM.IdDetalle;
END
GO

-- GET BY ID
CREATE PROCEDURE sp_DetalleMatricula_GetById @IdDetalle NVARCHAR(30)
AS
BEGIN
	SELECT M.IdMatricula 'N° Matricula', DM.IdDetalle 'DetalleMatricula', C.Nombre 'Curso',cm.IdCampus+A.IdAula + ' Sede: ' + s.Nombre as 'Aula',
	A.Horario, c.NumCreditos, DM.FechaInscripcion, DM.Estado,
	CASE 
        WHEN DM.Estado = 'Retirado del Curso' THEN DM.FechaRetiro
        ELSE NULL
    END AS 'FechaRetiro'
	FROM DetalleMatricula DM INNER JOIN Matricula M ON DM.IdMatricula = M.IdMatricula INNER JOIN Asignacion A ON 
	DM.IdAsignacion = A.IdAsignacion INNER JOIN Curso C ON A.IdCurso = C.IdCurso INNER JOIN Aula aa ON A.IdAula = aa.IdAula INNER JOIN Campus cm ON 
	aa.IdCampus = cm.IdCampus INNER JOIN Sede s ON cm.IdSede = s.IdSede WHERE IdDetalle = @IdDetalle;
END
GO

-- PROCEDIMIENTO PARA REGISTRAR UN NUEVO DETALLE
CREATE OR ALTER PROCEDURE sp_DetalleMatricula_Insert
    @IdMatricula NVARCHAR(20),
    @IdAsignacion NVARCHAR(10)
AS
BEGIN
set dateformat dmy
    DECLARE @Prefijo NVARCHAR(30) = @IdMatricula + @IdAsignacion,
            @Correlativo INT = 1,
            @IdDetalle NVARCHAR(30),
			@Estado NVARCHAR(20) = 'Registrado al Curso';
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

-- UPDATE
CREATE PROCEDURE sp_DetalleMatricula_Update
    @IdDetalle NVARCHAR(30),
    @IdMatricula NVARCHAR(20),
    @IdAsignacion NVARCHAR(10)
AS
BEGIN
set dateformat dmy
    UPDATE DetalleMatricula
    SET IdMatricula = @IdMatricula,
        IdAsignacion = @IdAsignacion,
		Estado = Estado,
		FechaInscripcion = GETDATE()
    WHERE IdDetalle = @IdDetalle;
END
GO

-- DELETE (
CREATE PROCEDURE sp_DetalleMatricula_Delete @IdDetalle NVARCHAR(30)
AS
BEGIN
set dateformat dmy
	update DetalleMatricula
	set Estado = 'Retirado del Curso', FechaRetiro = GETDATE()
    WHERE IdDetalle = @IdDetalle;
END
GO

CREATE PROCEDURE sp_LoginUsuario
    @Usuario NVARCHAR(100), -- Puede ser IdUsuario o Correo
    @Contrasena NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT IdUsuario, Correo, Contrasena, TipoUsuario
    FROM Usuario
    WHERE (IdUsuario = @Usuario OR Correo = @Usuario)
      AND Contrasena = @Contrasena
END
GO