
IF DB_ID('SistemaReparacionesDB') IS NULL
    CREATE DATABASE SistemaReparacionesDB;
GO

USE SistemaReparacionesDB;
GO

/*
   1. TABLAS
*/
IF OBJECT_ID('dbo.Usuarios', 'U') IS NULL
CREATE TABLE Usuarios (
    UsuarioID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(120) NOT NULL,
    CorreoElectronico VARCHAR(150) NOT NULL UNIQUE,
    Telefono VARCHAR(25) NULL,
    ClaveHash VARCHAR(255) NOT NULL,
    Activo BIT NOT NULL DEFAULT 1,
    Rol VARCHAR(20) NOT NULL
        CONSTRAINT DF_Usuarios_Rol DEFAULT 'Usuario'
        CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('Administrador', 'Usuario'))
);
GO

IF COL_LENGTH('dbo.Usuarios', 'Rol') IS NULL
BEGIN
    ALTER TABLE Usuarios ADD Rol VARCHAR(20) NOT NULL
        CONSTRAINT DF_Usuarios_Rol DEFAULT 'Usuario'
        CONSTRAINT CK_Usuarios_Rol CHECK (Rol IN ('Administrador', 'Usuario'));


    EXEC('UPDATE Usuarios SET Rol = ''Administrador''
          WHERE CorreoElectronico IN (''yariela@padilla.com'', ''adielvalverde@gmail.com'')');
END
GO

IF OBJECT_ID('dbo.Equipos', 'U') IS NULL
CREATE TABLE Equipos (
    EquipoID INT IDENTITY(1,1) PRIMARY KEY,
    TipoEquipo VARCHAR(80) NOT NULL,
    Modelo VARCHAR(100) NOT NULL,
    UsuarioID INT NOT NULL,
    CONSTRAINT FK_Equipos_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES Usuarios(UsuarioID)
);
GO

IF OBJECT_ID('dbo.Tecnicos', 'U') IS NULL
CREATE TABLE Tecnicos (
    TecnicoID INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(120) NOT NULL,
    Especialidad VARCHAR(100) NOT NULL
);
GO

IF OBJECT_ID('dbo.Reparaciones', 'U') IS NULL
CREATE TABLE Reparaciones (
    ReparacionID INT IDENTITY(1,1) PRIMARY KEY,
    EquipoID INT NOT NULL,
    FechaSolicitud DATETIME NOT NULL DEFAULT GETDATE(),
    Estado VARCHAR(40) NOT NULL DEFAULT 'Pendiente',
    CONSTRAINT FK_Reparaciones_Equipos FOREIGN KEY (EquipoID)
        REFERENCES Equipos(EquipoID)
);
GO

IF OBJECT_ID('dbo.Asignaciones', 'U') IS NULL
CREATE TABLE Asignaciones (
    AsignacionID INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL,
    TecnicoID INT NOT NULL,
    FechaAsignacion DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_Asignaciones_Reparaciones FOREIGN KEY (ReparacionID)
        REFERENCES Reparaciones(ReparacionID),
    CONSTRAINT FK_Asignaciones_Tecnicos FOREIGN KEY (TecnicoID)
        REFERENCES Tecnicos(TecnicoID)
);
GO

IF OBJECT_ID('dbo.DetallesReparacion', 'U') IS NULL
CREATE TABLE DetallesReparacion (
    DetalleID INT IDENTITY(1,1) PRIMARY KEY,
    ReparacionID INT NOT NULL,
    Descripcion VARCHAR(500) NOT NULL,
    FechaInicio DATETIME NULL,
    FechaFin DATETIME NULL,
    CONSTRAINT FK_DetallesReparacion_Reparaciones FOREIGN KEY (ReparacionID)
        REFERENCES Reparaciones(ReparacionID)
);
GO

/*
   2. PROCEDIMIENTOS: USUARIOS
*/
CREATE OR ALTER PROCEDURE sp_Usuarios_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT UsuarioID, Nombre, CorreoElectronico, Telefono, Activo, Rol
    FROM Usuarios
    WHERE Activo = 1
    ORDER BY UsuarioID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_ObtenerPorCorreo
    @CorreoElectronico VARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    -- Lo usa el login: devuelve el usuario (activo o no) y su clave cifrada.
    SELECT TOP 1 UsuarioID, Nombre, CorreoElectronico, Telefono, ClaveHash, Activo, Rol
    FROM Usuarios
    WHERE CorreoElectronico = @CorreoElectronico;
END;
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Insertar
    @Nombre VARCHAR(120),
    @CorreoElectronico VARCHAR(150),
    @Telefono VARCHAR(25) = NULL,
    @ClaveHash VARCHAR(255),
    @Rol VARCHAR(20) = 'Usuario'
AS
BEGIN
    SET NOCOUNT ON;


    IF EXISTS (SELECT 1 FROM Usuarios WHERE CorreoElectronico = @CorreoElectronico AND Activo = 0)
    BEGIN
        UPDATE Usuarios
        SET Nombre = @Nombre,
            Telefono = @Telefono,
            ClaveHash = @ClaveHash,
            Rol = @Rol,
            Activo = 1
        WHERE CorreoElectronico = @CorreoElectronico;
    END
    ELSE
    BEGIN
        INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, ClaveHash, Rol)
        VALUES (@Nombre, @CorreoElectronico, @Telefono, @ClaveHash, @Rol);
    END
END;
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Actualizar
    @UsuarioID INT,
    @Nombre VARCHAR(120),
    @CorreoElectronico VARCHAR(150),
    @Telefono VARCHAR(25) = NULL,
    @Activo BIT,
    @Rol VARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuarios
    SET Nombre = @Nombre,
        CorreoElectronico = @CorreoElectronico,
        Telefono = @Telefono,
        Activo = @Activo,
        Rol = @Rol
    WHERE UsuarioID = @UsuarioID;
END;
GO

-- Cambia solo la clave (se usa al editar un usuario con contrasena nueva)
CREATE OR ALTER PROCEDURE sp_Usuarios_CambiarClave
    @UsuarioID INT,
    @ClaveHash VARCHAR(255)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Usuarios
    SET ClaveHash = @ClaveHash
    WHERE UsuarioID = @UsuarioID;
END;
GO

CREATE OR ALTER PROCEDURE sp_Usuarios_Eliminar
    @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Usuarios
    WHERE UsuarioID = @UsuarioID;
END;
GO

/*
   3. PROCEDIMIENTOS: EQUIPOS
*/
CREATE OR ALTER PROCEDURE sp_Equipos_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.EquipoID,
        e.TipoEquipo,
        e.Modelo,
        e.UsuarioID,
        u.Nombre AS NombreUsuario
    FROM Equipos e
    INNER JOIN Usuarios u ON e.UsuarioID = u.UsuarioID
    ORDER BY e.EquipoID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Insertar
    @TipoEquipo VARCHAR(80),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Equipos (TipoEquipo, Modelo, UsuarioID)
    VALUES (@TipoEquipo, @Modelo, @UsuarioID);
END;
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Actualizar
    @EquipoID INT,
    @TipoEquipo VARCHAR(80),
    @Modelo VARCHAR(100),
    @UsuarioID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Equipos
    SET TipoEquipo = @TipoEquipo,
        Modelo = @Modelo,
        UsuarioID = @UsuarioID
    WHERE EquipoID = @EquipoID;
END;
GO

CREATE OR ALTER PROCEDURE sp_Equipos_Eliminar
    @EquipoID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Equipos
    WHERE EquipoID = @EquipoID;
END;
GO

/* 
   4. PROCEDIMIENTOS: TECNICOS
 */
CREATE OR ALTER PROCEDURE sp_Tecnicos_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TecnicoID,
        Nombre,
        Especialidad
    FROM Tecnicos
    ORDER BY TecnicoID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Insertar
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Tecnicos (Nombre, Especialidad)
    VALUES (@Nombre, @Especialidad);
END;
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Actualizar
    @TecnicoID INT,
    @Nombre VARCHAR(100),
    @Especialidad VARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Tecnicos
    SET Nombre = @Nombre,
        Especialidad = @Especialidad
    WHERE TecnicoID = @TecnicoID;
END;
GO

CREATE OR ALTER PROCEDURE sp_Tecnicos_Eliminar
    @TecnicoID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Tecnicos
    WHERE TecnicoID = @TecnicoID;
END;
GO

/* 
   5. PROCEDIMIENTOS: REPARACIONES
   (el listado ahora incluye el equipo para mostrarlo en pantalla)
*/
CREATE OR ALTER PROCEDURE sp_Reparaciones_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        r.ReparacionID,
        r.EquipoID,
        e.TipoEquipo,
        e.Modelo,
        r.FechaSolicitud,
        r.Estado
    FROM Reparaciones r
    INNER JOIN Equipos e ON r.EquipoID = e.EquipoID
    ORDER BY r.ReparacionID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_Reparaciones_Insertar
    @EquipoID INT,
    @FechaSolicitud DATETIME,
    @Estado VARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Reparaciones (EquipoID, FechaSolicitud, Estado)
    VALUES (@EquipoID, @FechaSolicitud, @Estado);
END;
GO

CREATE OR ALTER PROCEDURE sp_Reparaciones_Actualizar
    @ReparacionID INT,
    @EquipoID INT,
    @FechaSolicitud DATETIME,
    @Estado VARCHAR(40)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Reparaciones
    SET EquipoID = @EquipoID,
        FechaSolicitud = @FechaSolicitud,
        Estado = @Estado
    WHERE ReparacionID = @ReparacionID;
END;
GO

CREATE OR ALTER PROCEDURE sp_Reparaciones_Eliminar
    @ReparacionID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Reparaciones
    WHERE ReparacionID = @ReparacionID;
END;
GO

/* 
   6. PROCEDIMIENTOS: ASIGNACIONES
   (el listado ahora incluye el nombre del tecnico)
    */
CREATE OR ALTER PROCEDURE sp_Asignaciones_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.AsignacionID,
        a.ReparacionID,
        a.TecnicoID,
        t.Nombre AS NombreTecnico,
        t.Especialidad,
        a.FechaAsignacion
    FROM Asignaciones a
    INNER JOIN Tecnicos t ON a.TecnicoID = t.TecnicoID
    ORDER BY a.AsignacionID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_Asignaciones_Insertar
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Asignaciones (ReparacionID, TecnicoID, FechaAsignacion)
    VALUES (@ReparacionID, @TecnicoID, @FechaAsignacion);
END;
GO

CREATE OR ALTER PROCEDURE sp_Asignaciones_Actualizar
    @AsignacionID INT,
    @ReparacionID INT,
    @TecnicoID INT,
    @FechaAsignacion DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Asignaciones
    SET ReparacionID = @ReparacionID,
        TecnicoID = @TecnicoID,
        FechaAsignacion = @FechaAsignacion
    WHERE AsignacionID = @AsignacionID;
END;
GO

CREATE OR ALTER PROCEDURE sp_Asignaciones_Eliminar
    @AsignacionID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM Asignaciones
    WHERE AsignacionID = @AsignacionID;
END;
GO

/* 
   7. PROCEDIMIENTOS: DETALLES DE REPARACION
    */
CREATE OR ALTER PROCEDURE sp_DetallesReparacion_Listar
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        DetalleID,
        ReparacionID,
        Descripcion,
        FechaInicio,
        FechaFin
    FROM DetallesReparacion
    ORDER BY DetalleID DESC;
END;
GO

CREATE OR ALTER PROCEDURE sp_DetallesReparacion_Insertar
    @ReparacionID INT,
    @Descripcion VARCHAR(500),
    @FechaInicio DATETIME = NULL,
    @FechaFin DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DetallesReparacion (ReparacionID, Descripcion, FechaInicio, FechaFin)
    VALUES (@ReparacionID, @Descripcion, @FechaInicio, @FechaFin);
END;
GO

CREATE OR ALTER PROCEDURE sp_DetallesReparacion_Actualizar
    @DetalleID INT,
    @ReparacionID INT,
    @Descripcion VARCHAR(500),
    @FechaInicio DATETIME = NULL,
    @FechaFin DATETIME = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE DetallesReparacion
    SET ReparacionID = @ReparacionID,
        Descripcion = @Descripcion,
        FechaInicio = @FechaInicio,
        FechaFin = @FechaFin
    WHERE DetalleID = @DetalleID;
END;
GO

CREATE OR ALTER PROCEDURE sp_DetallesReparacion_Eliminar
    @DetalleID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM DetallesReparacion
    WHERE DetalleID = @DetalleID;
END;
GO

IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE CorreoElectronico = 'yariela@padilla.com')
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, ClaveHash, Activo, Rol)
    VALUES (
        'Yariela Prueba',
        'yariela@padilla.com',
        '85669496',
        LOWER(CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '1234'), 2)),
        1,
        'Administrador'
    );
END;
GO


   
IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE CorreoElectronico = 'adielvalverde@gmail.com')
BEGIN
    INSERT INTO Usuarios (Nombre, CorreoElectronico, Telefono, ClaveHash, Activo, Rol)
    VALUES (
        'Adiel Soto',
        'adielvalverde@gmail.com',
        NULL,
        '5d63f0583255ab78cb8460f555225b1346d44ad6326b94b20d75bc068296ae86',
        1,
        'Administrador'
    );
END;
GO


IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE Rol = 'Administrador' AND Activo = 1)
    UPDATE Usuarios
    SET Rol = 'Administrador'
    WHERE UsuarioID = (SELECT MIN(UsuarioID) FROM Usuarios WHERE Activo = 1);
GO

SELECT UsuarioID, Nombre, CorreoElectronico, Rol, Activo FROM Usuarios;
GO
