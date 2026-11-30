-- INTEGRANTES DEL EQUIPO
-- Alisson Elizabeth Zepeda Miranda - ZM100124
-- Jose Victor Rodriguez Argueta - RA101924

USE master;
GO
CREATE DATABASE staffy;
GO
ALTER DATABASE staffy SET AUTO_CLOSE OFF;
GO
USE staffy;
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- ============================
-- CATÁLOGOS BÁSICOS
-- ============================
CREATE TABLE departamentos (
    id_departamento INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    departamento VARCHAR(60) NOT NULL
);

CREATE TABLE dominios (
    id_dominio INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    dominio VARCHAR(20) NOT NULL
);

CREATE TABLE cargos (
    id_cargo INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    cargo VARCHAR(80) NOT NULL UNIQUE
);

CREATE TABLE roles (
    id_rol INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    rol VARCHAR(30) NOT NULL,
    descripcion VARCHAR(150) NOT NULL
);

CREATE TABLE permisos (
    id_permiso INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    permiso VARCHAR(60) NOT NULL,
    grupo VARCHAR(30) NOT NULL,
    solo_administrador INT NOT NULL
);

CREATE TABLE permisos_rol (
    id_permiso_rol INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    id_rol INT NOT NULL,
    id_permiso INT NOT NULL
);

CREATE TABLE estado_colaboradores (
    id_estado_colaborador INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    estado_colaborador VARCHAR(10) NOT NULL
);

CREATE TABLE estado_usuarios (
    id_estado_usuario INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    estado_usuario VARCHAR(10) NOT NULL
);

CREATE TABLE estado_solicitudes (
    id_estado_solicitud INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    estado_solicitud VARCHAR(10) NOT NULL
);

CREATE TABLE tipo_referencias (
    id_tipo_referencia INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    tipo_referencia VARCHAR(10) NOT NULL
);

CREATE TABLE tipos_accion (
    id_tipo_accion INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    tipo_accion VARCHAR(100) NOT NULL,
    categoria VARCHAR(50) NOT NULL
);

CREATE TABLE categorias_notificacion (
    id_categoria_notificacion INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    categoria VARCHAR(20) NOT NULL
);

-- ============================
-- EMPRESA Y CONFIGURACIÓN
-- ============================
CREATE TABLE empresa (
    id_empresa INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    nombre_empresa VARCHAR(120) NOT NULL,
    nit VARCHAR(20) NOT NULL,
    nrc VARCHAR(20) NOT NULL,
    correo VARCHAR(120) NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    direccion VARCHAR(200) NOT NULL,
    CONSTRAINT chk_empresa_singleton CHECK (id_empresa = 1)
);

CREATE TABLE configuraciones (
    id_configuracion INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    clave VARCHAR(40) NOT NULL UNIQUE,
    valor VARCHAR(260) NOT NULL,
    categoria VARCHAR(30) NOT NULL,
    descripcion VARCHAR(150) NULL
);

-- ============================
-- COLABORADORES Y HOJA DE VIDA
-- ============================
CREATE TABLE colaboradores (
    id_colaborador INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    correo VARCHAR(120) NOT NULL UNIQUE,
    dui VARCHAR(10) NULL,
    objetivo VARCHAR(300) NULL,
    foto VARBINARY(MAX) NULL,
    fecha_ingreso DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_baja DATETIME NULL,
    fecha_nacimiento DATE NULL,
    fecha_inicio_laboral DATE NULL,
    id_cargo INT NULL,
    id_departamento INT NOT NULL,
    id_estado_colaborador INT NOT NULL DEFAULT 1,
    id_usuario_registro INT NULL
);

CREATE TABLE formaciones (
    id_formacion INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    titulo VARCHAR(120) NOT NULL,
    anio_inicio INT NOT NULL,
    anio_fin INT NOT NULL,
    id_colaborador INT NOT NULL
);

CREATE TABLE experiencias (
    id_experiencia INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    cargo VARCHAR(80) NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    anio_inicio INT NOT NULL,
    anio_fin INT NULL,
    descripcion NVARCHAR(500) NULL,
    id_colaborador INT NOT NULL
);

CREATE TABLE habilidades (
    id_habilidad INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    habilidad VARCHAR(60) NOT NULL UNIQUE
);

CREATE TABLE habilidades_colaborador (
    id_habilidad_colaborador INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    id_colaborador INT NOT NULL,
    id_habilidad INT NOT NULL,
    tipo_habilidad VARCHAR(10) NULL,
    CONSTRAINT CK_habilidades_colaborador_tipo_habilidad
        CHECK (tipo_habilidad IN ('Blanda', 'Tecnica'))
);

-- Documentos adjuntos a formaciones y habilidades.
CREATE TABLE documentos_formacion (
    id_documento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    id_formacion INT NOT NULL,
    nombre_archivo NVARCHAR(255) NOT NULL,
    tipo_mime VARCHAR(100) NOT NULL,
    contenido VARBINARY(MAX) NOT NULL,
    fecha_carga DATETIME2 NOT NULL
        CONSTRAINT DF_documentos_formacion_fecha DEFAULT SYSDATETIME(),
    CONSTRAINT FK_documentos_formacion FOREIGN KEY (id_formacion)
        REFERENCES dbo.formaciones(id_formacion) ON DELETE CASCADE
);

CREATE TABLE documentos_habilidad (
    id_documento INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    id_habilidad_colaborador INT NOT NULL,
    nombre_archivo NVARCHAR(255) NOT NULL,
    tipo_mime VARCHAR(100) NOT NULL,
    contenido VARBINARY(MAX) NOT NULL,
    fecha_carga DATETIME2 NOT NULL
        CONSTRAINT DF_documentos_habilidad_fecha DEFAULT SYSDATETIME(),
    CONSTRAINT FK_documentos_habilidad FOREIGN KEY (id_habilidad_colaborador)
        REFERENCES dbo.habilidades_colaborador(id_habilidad_colaborador) ON DELETE CASCADE
);

CREATE TABLE competencias (
    id_competencia INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    competencia VARCHAR(60) NOT NULL UNIQUE
);

CREATE TABLE competencias_colaborador (
    id_competencia_colaborador INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    id_colaborador INT NOT NULL,
    id_competencia INT NOT NULL,
    id_dominio INT NOT NULL
);

CREATE TABLE referencias (
    id_referencia INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    nombre VARCHAR(120) NOT NULL,
    telefono VARCHAR(20) NOT NULL,
    id_tipo_referencia INT NOT NULL,
    id_colaborador INT NOT NULL
);

-- ============================
-- USUARIOS Y SEGURIDAD
-- ============================
CREATE TABLE usuarios (
    id_usuario INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    nombre_usuario VARCHAR(40) NOT NULL UNIQUE,
    nombre VARCHAR(120) NOT NULL,
    correo VARCHAR(120) NOT NULL,
    clave VARCHAR(2000) NOT NULL,
    debe_cambiar_clave INT NOT NULL DEFAULT 0,
    intentos_fallidos INT NOT NULL DEFAULT 0,
    bloqueado_hasta DATETIME NULL,
    bloqueos_temporales INT NOT NULL DEFAULT 0,
    ultimo_acceso DATETIME NULL,
    fecha_creacion DATETIME NOT NULL DEFAULT GETDATE(),
    id_rol INT NOT NULL,
    id_estado_usuario INT NOT NULL DEFAULT 1,
    id_colaborador INT NULL,
    id_usuario_creador INT NULL
);

CREATE TABLE permisos_usuario (
    id_permiso_usuario INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    id_usuario INT NOT NULL,
    id_permiso INT NOT NULL
);

CREATE TABLE sesiones (
    id_sesion INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    inicio DATETIME NOT NULL DEFAULT GETDATE(),
    ultima_actividad DATETIME NOT NULL DEFAULT GETDATE(),
    fin DATETIME NULL,
    id_usuario INT NOT NULL
);

CREATE TABLE pines_recuperacion (
    id_pin INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    pin VARCHAR(2000) NOT NULL,
    fecha_creacion DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_vencimiento DATETIME NOT NULL,
    intentos INT NOT NULL DEFAULT 0,
    usado INT NOT NULL DEFAULT 0,
    pin_validado BIT NOT NULL DEFAULT 0,
    id_usuario INT NOT NULL
);

CREATE TABLE solicitudes_contrasena (
    id_solicitud INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    mensaje VARCHAR(300) NULL,
    fecha_solicitud DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_atencion DATETIME NULL,
    id_usuario INT NOT NULL,
    id_estado_solicitud INT NOT NULL DEFAULT 1,
    id_usuario_atiende INT NULL
);

-- ============================
-- HISTORIAL Y NOTIFICACIONES
-- ============================
CREATE TABLE actividades (
    id_actividad INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    fecha_hora DATETIME NOT NULL DEFAULT GETDATE(),
    detalle VARCHAR(300) NOT NULL,
    id_usuario INT NULL,
    id_tipo_accion INT NOT NULL,
    id_colaborador INT NULL,
    id_usuario_afectado INT NULL
);

CREATE TABLE detalle_actividades (
    id_detalle_actividad INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    campo VARCHAR(60) NOT NULL,
    valor_anterior VARCHAR(300) NULL,
    valor_nuevo VARCHAR(300) NULL,
    id_actividad INT NOT NULL
);

CREATE TABLE notificaciones (
    id_notificacion INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    tipo VARCHAR(30) NOT NULL,
    titulo VARCHAR(100) NOT NULL,
    mensaje VARCHAR(250) NOT NULL,
    fecha_hora DATETIME NOT NULL DEFAULT GETDATE(),
    id_categoria_notificacion INT NOT NULL,
    id_actividad INT NULL,
    id_solicitud INT NULL
);

CREATE TABLE notificaciones_usuario (
    id_notificacion_usuario INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    leida INT NOT NULL DEFAULT 0,
    fecha_lectura DATETIME NULL,
    id_notificacion INT NOT NULL,
    id_usuario INT NOT NULL
);

CREATE TABLE preferencias_notificaciones (
    id_usuario INT NOT NULL PRIMARY KEY,
    avisos_emergentes BIT NOT NULL CONSTRAINT DF_pref_emergentes DEFAULT 1,
    sonido BIT NOT NULL CONSTRAINT DF_pref_sonido DEFAULT 0,
    avisos_solicitudes BIT NOT NULL CONSTRAINT DF_pref_solicitudes DEFAULT 1
);

-- ============================
-- PERFILES HEREDADOS
-- ============================
CREATE TABLE perfil_competencias (
    id_usuario int NOT NULL,
    id_competencia int NOT NULL,
    id_dominio int NOT NULL,
 CONSTRAINT PK_perfil_competencias PRIMARY KEY (id_usuario,
    id_competencia
)
);

CREATE TABLE perfil_experiencias (
    id_experiencia int IDENTITY(1,1) NOT NULL,
    id_usuario int NOT NULL,
    cargo nvarchar(120) NOT NULL,
    entidad nvarchar(150) NOT NULL,
    anio_inicio int NOT NULL,
    anio_fin int NULL,
    descripcion nvarchar(500) NULL,
PRIMARY KEY (id_experiencia
)
);

CREATE TABLE perfil_formaciones (
    id_formacion int IDENTITY(1,1) NOT NULL,
    id_usuario int NOT NULL,
    institucion nvarchar(150) NOT NULL,
    titulo nvarchar(150) NOT NULL,
    anio_inicio int NOT NULL,
    anio_fin int NULL,
    nombre_diploma nvarchar(255) NULL,
    diploma_mime varchar(100) NULL,
    diploma varbinary(max) NULL,
PRIMARY KEY (id_formacion
)
);

CREATE TABLE perfil_habilidades (
    id_usuario int NOT NULL,
    id_habilidad int NOT NULL,
    tipo_habilidad varchar(10) NULL,
 CONSTRAINT PK_perfil_habilidades PRIMARY KEY (id_usuario,
    id_habilidad
)
);

CREATE TABLE perfiles_usuario (
    id_usuario int NOT NULL,
    telefono varchar(20) NULL,
    biografia nvarchar(500) NULL,
    foto varbinary(max) NULL,
    foto_mime varchar(80) NULL,
    fecha_actualizacion datetime2(7) NOT NULL,
PRIMARY KEY (id_usuario
)
);

ALTER TABLE dbo.perfiles_usuario ADD  CONSTRAINT DF_perfiles_usuario_fecha  DEFAULT (sysdatetime()) FOR fecha_actualizacion;

ALTER TABLE dbo.perfil_competencias  WITH CHECK ADD  CONSTRAINT FK_perfil_competencias_catalogo FOREIGN KEY(id_competencia)
REFERENCES dbo.competencias (id_competencia);

ALTER TABLE dbo.perfil_competencias  WITH CHECK ADD  CONSTRAINT FK_perfil_competencias_dominio FOREIGN KEY(id_dominio)
REFERENCES dbo.dominios (id_dominio);

ALTER TABLE dbo.perfil_competencias  WITH CHECK ADD  CONSTRAINT FK_perfil_competencias_usuario FOREIGN KEY(id_usuario)
REFERENCES dbo.usuarios (id_usuario);

ALTER TABLE dbo.perfil_experiencias  WITH CHECK ADD  CONSTRAINT FK_perfil_experiencias_usuario FOREIGN KEY(id_usuario)
REFERENCES dbo.usuarios (id_usuario);

ALTER TABLE dbo.perfil_formaciones  WITH CHECK ADD  CONSTRAINT FK_perfil_formaciones_usuario FOREIGN KEY(id_usuario)
REFERENCES dbo.usuarios (id_usuario);

ALTER TABLE dbo.perfil_habilidades  WITH CHECK ADD  CONSTRAINT FK_perfil_habilidades_catalogo FOREIGN KEY(id_habilidad)
REFERENCES dbo.habilidades (id_habilidad);

ALTER TABLE dbo.perfil_habilidades  WITH CHECK ADD  CONSTRAINT FK_perfil_habilidades_usuario FOREIGN KEY(id_usuario)
REFERENCES dbo.usuarios (id_usuario);

ALTER TABLE dbo.perfiles_usuario  WITH CHECK ADD  CONSTRAINT FK_perfiles_usuario_usuario FOREIGN KEY(id_usuario)
REFERENCES dbo.usuarios (id_usuario);

ALTER TABLE dbo.perfil_experiencias  WITH CHECK ADD  CONSTRAINT CK_perfil_experiencias_anios CHECK  ((anio_inicio>=(1950) AND anio_inicio<=(2100) AND (anio_fin IS NULL OR anio_fin>=anio_inicio AND anio_fin<=(2100))));

ALTER TABLE dbo.perfil_formaciones  WITH CHECK ADD  CONSTRAINT CK_perfil_formaciones_anios CHECK  ((anio_inicio>=(1950) AND anio_inicio<=(2100) AND (anio_fin IS NULL OR anio_fin>=anio_inicio AND anio_fin<=(2100))));

ALTER TABLE dbo.perfil_habilidades  WITH CHECK ADD  CONSTRAINT CK_perfil_habilidades_tipo CHECK  ((tipo_habilidad='Tecnica' OR tipo_habilidad='Blanda' OR tipo_habilidad IS NULL));

-- ============================
-- LLAVES FORÁNEAS
-- ============================
ALTER TABLE permisos_rol ADD CONSTRAINT fk_roles_permisos_rol FOREIGN KEY (id_rol) REFERENCES roles(id_rol);
ALTER TABLE permisos_rol ADD CONSTRAINT fk_permisos_permisos_rol FOREIGN KEY (id_permiso) REFERENCES permisos(id_permiso);

ALTER TABLE colaboradores ADD CONSTRAINT fk_departamentos_colaboradores FOREIGN KEY (id_departamento) REFERENCES departamentos(id_departamento);
ALTER TABLE colaboradores ADD CONSTRAINT fk_estado_colaboradores_fk FOREIGN KEY (id_estado_colaborador) REFERENCES estado_colaboradores(id_estado_colaborador);
ALTER TABLE colaboradores ADD CONSTRAINT fk_usuarios_colaboradores_reg FOREIGN KEY (id_usuario_registro) REFERENCES usuarios(id_usuario);
ALTER TABLE colaboradores ADD CONSTRAINT fk_cargos_colaboradores FOREIGN KEY (id_cargo) REFERENCES cargos(id_cargo);

ALTER TABLE formaciones ADD CONSTRAINT fk_colaboradores_formaciones FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);

ALTER TABLE experiencias ADD CONSTRAINT fk_colaboradores_experiencias FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);

ALTER TABLE habilidades_colaborador ADD CONSTRAINT fk_colaboradores_hab_col FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);
ALTER TABLE habilidades_colaborador ADD CONSTRAINT fk_habilidades_hab_col FOREIGN KEY (id_habilidad) REFERENCES habilidades(id_habilidad);

ALTER TABLE competencias_colaborador ADD CONSTRAINT fk_colaboradores_comp_col FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);
ALTER TABLE competencias_colaborador ADD CONSTRAINT fk_competencias_comp_col FOREIGN KEY (id_competencia) REFERENCES competencias(id_competencia);
ALTER TABLE competencias_colaborador ADD CONSTRAINT fk_dominios_comp_col FOREIGN KEY (id_dominio) REFERENCES dominios(id_dominio);

ALTER TABLE referencias ADD CONSTRAINT fk_colaboradores_referencias FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);
ALTER TABLE referencias ADD CONSTRAINT fk_tipo_ref_referencias FOREIGN KEY (id_tipo_referencia) REFERENCES tipo_referencias(id_tipo_referencia);

ALTER TABLE usuarios ADD CONSTRAINT fk_roles_usuarios FOREIGN KEY (id_rol) REFERENCES roles(id_rol);
ALTER TABLE usuarios ADD CONSTRAINT fk_estado_usuarios_fk FOREIGN KEY (id_estado_usuario) REFERENCES estado_usuarios(id_estado_usuario);
ALTER TABLE usuarios ADD CONSTRAINT fk_colaboradores_usuarios FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);
ALTER TABLE usuarios ADD CONSTRAINT fk_usuarios_creador FOREIGN KEY (id_usuario_creador) REFERENCES usuarios(id_usuario);

-- Cada colaborador puede estar vinculado a una sola cuenta.
-- Permite usuarios sin colaborador para el primer uso y la vinculación posterior.
CREATE UNIQUE INDEX UX_usuarios_id_colaborador_vinculado
    ON dbo.usuarios(id_colaborador)
    WHERE id_colaborador IS NOT NULL;

ALTER TABLE permisos_usuario ADD CONSTRAINT fk_usuarios_permisos_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);
ALTER TABLE permisos_usuario ADD CONSTRAINT fk_permisos_permisos_usuario FOREIGN KEY (id_permiso) REFERENCES permisos(id_permiso);

ALTER TABLE sesiones ADD CONSTRAINT fk_usuarios_sesiones FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);
ALTER TABLE pines_recuperacion ADD CONSTRAINT fk_usuarios_pines FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);

ALTER TABLE solicitudes_contrasena ADD CONSTRAINT fk_usuarios_solicitudes FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);
ALTER TABLE solicitudes_contrasena ADD CONSTRAINT fk_estado_sol_solicitudes FOREIGN KEY (id_estado_solicitud) REFERENCES estado_solicitudes(id_estado_solicitud);
ALTER TABLE solicitudes_contrasena ADD CONSTRAINT fk_usuarios_atiende FOREIGN KEY (id_usuario_atiende) REFERENCES usuarios(id_usuario);

ALTER TABLE actividades ADD CONSTRAINT fk_usuarios_actividades FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);
ALTER TABLE actividades ADD CONSTRAINT fk_tipos_accion_actividades FOREIGN KEY (id_tipo_accion) REFERENCES tipos_accion(id_tipo_accion);
ALTER TABLE actividades ADD CONSTRAINT fk_colaboradores_actividades FOREIGN KEY (id_colaborador) REFERENCES colaboradores(id_colaborador);
ALTER TABLE actividades ADD CONSTRAINT fk_usuarios_afectados FOREIGN KEY (id_usuario_afectado) REFERENCES usuarios(id_usuario);

ALTER TABLE detalle_actividades ADD CONSTRAINT fk_actividades_detalle FOREIGN KEY (id_actividad) REFERENCES actividades(id_actividad);

ALTER TABLE notificaciones ADD CONSTRAINT fk_cat_notif_notificaciones FOREIGN KEY (id_categoria_notificacion) REFERENCES categorias_notificacion(id_categoria_notificacion);
ALTER TABLE notificaciones ADD CONSTRAINT fk_actividades_notificaciones FOREIGN KEY (id_actividad) REFERENCES actividades(id_actividad);
ALTER TABLE notificaciones ADD CONSTRAINT fk_solicitudes_notificaciones FOREIGN KEY (id_solicitud) REFERENCES solicitudes_contrasena(id_solicitud);

ALTER TABLE notificaciones_usuario ADD CONSTRAINT fk_notificaciones_notif_usuario FOREIGN KEY (id_notificacion) REFERENCES notificaciones(id_notificacion);
ALTER TABLE notificaciones_usuario ADD CONSTRAINT fk_usuarios_notif_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);

ALTER TABLE preferencias_notificaciones ADD CONSTRAINT FK_pref_usuario FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);

-- ============================
-- INDICES DE RENDIMIENTO
-- ============================
CREATE INDEX [IX_Staffly_actividades_id_usuario] ON dbo.[actividades] (id_usuario, fecha_hora);
CREATE INDEX [IX_Staffly_actividades_id_colaborador] ON dbo.[actividades] (id_colaborador);
CREATE INDEX [IX_Staffly_actividades_id_usuario_afectado] ON dbo.[actividades] (id_usuario_afectado);
CREATE INDEX [IX_Staffly_colaboradores_id_departamento] ON dbo.[colaboradores] (id_departamento, id_estado_colaborador);
CREATE INDEX [IX_Staffly_colaboradores_id_cargo] ON dbo.[colaboradores] (id_cargo);
CREATE INDEX [IX_Staffly_usuarios_id_rol] ON dbo.[usuarios] (id_rol, id_estado_usuario);
CREATE INDEX [IX_Staffly_detalle_actividades_id_actividad] ON dbo.[detalle_actividades] (id_actividad);
CREATE INDEX [IX_Staffly_experiencias_id_colaborador] ON dbo.[experiencias] (id_colaborador);
CREATE INDEX [IX_Staffly_formaciones_id_colaborador] ON dbo.[formaciones] (id_colaborador);
CREATE INDEX [IX_Staffly_habilidades_colaborador_id_colaborador] ON dbo.[habilidades_colaborador] (id_colaborador, id_habilidad);
CREATE INDEX [IX_Staffly_habilidades_colaborador_id_habilidad] ON dbo.[habilidades_colaborador] (id_habilidad);
CREATE INDEX [IX_Staffly_competencias_colaborador_id_colaborador] ON dbo.[competencias_colaborador] (id_colaborador, id_competencia);
CREATE INDEX [IX_Staffly_competencias_colaborador_id_competencia] ON dbo.[competencias_colaborador] (id_competencia);
CREATE INDEX [IX_Staffly_referencias_id_colaborador] ON dbo.[referencias] (id_colaborador);
CREATE INDEX [IX_Staffly_documentos_formacion_id_formacion] ON dbo.[documentos_formacion] (id_formacion);
CREATE INDEX [IX_Staffly_documentos_habilidad_id_habilidad_colaborador] ON dbo.[documentos_habilidad] (id_habilidad_colaborador);
CREATE INDEX [IX_Staffly_permisos_rol_id_rol] ON dbo.[permisos_rol] (id_rol, id_permiso);
CREATE INDEX [IX_Staffly_permisos_usuario_id_usuario] ON dbo.[permisos_usuario] (id_usuario, id_permiso);
CREATE INDEX [IX_Staffly_notificaciones_usuario_id_usuario] ON dbo.[notificaciones_usuario] (id_usuario, leida, id_notificacion);
CREATE INDEX [IX_Staffly_notificaciones_usuario_id_notificacion] ON dbo.[notificaciones_usuario] (id_notificacion);
CREATE INDEX [IX_Staffly_pines_recuperacion_id_usuario] ON dbo.[pines_recuperacion] (id_usuario, fecha_creacion);
CREATE INDEX [IX_Staffly_sesiones_id_usuario] ON dbo.[sesiones] (id_usuario, fin);
CREATE INDEX [IX_Staffly_solicitudes_contrasena_id_usuario] ON dbo.[solicitudes_contrasena] (id_usuario, id_estado_solicitud);

-- ============================
-- DATOS INICIALES
-- ============================
INSERT INTO estado_colaboradores (estado_colaborador) VALUES ('Activo'), ('Inactivo');
INSERT INTO estado_usuarios (estado_usuario) VALUES ('Activo'), ('Inactivo'), ('Bloqueado');
INSERT INTO estado_solicitudes (estado_solicitud) VALUES ('Pendiente'), ('Atendida');
INSERT INTO tipo_referencias (tipo_referencia) VALUES ('Personal'), ('Laboral');
INSERT INTO categorias_notificacion (categoria) VALUES ('Colaboradores'), ('Usuarios'), ('Sistema'), ('Seguridad');
INSERT INTO dominios (dominio) VALUES ('Básico'), ('Intermedio'), ('Avanzado');

INSERT INTO departamentos (departamento) VALUES 
('Tecnología'), ('Finanzas'), ('Marketing'), ('Recursos Humanos'), ('Operaciones'), ('Comercial');

INSERT INTO cargos (cargo) VALUES 
('Gerente'), ('Analista'), ('Desarrollador'), ('Asistente'), ('Supervisor');

INSERT INTO roles (rol, descripcion) VALUES 
('Administrador', 'Acceso a todo el sistema'),
('Operador', 'Ingresa, actualiza y busca hojas de vida'),
('Colaborador', 'Acceso exclusivo a su propio perfil y credenciales');

INSERT INTO permisos (permiso, grupo, solo_administrador) VALUES 
('Ver colaboradores', 'Colaboradores', 0),
('Registrar colaboradores', 'Colaboradores', 0),
('Actualizar colaboradores', 'Colaboradores', 0),
('Dar de baja colaboradores', 'Colaboradores', 0),
('Realizar búsquedas', 'Búsquedas', 0),
('Ver historial de actividades', 'Sistema', 1),
('Gestionar usuarios', 'Sistema', 1),
('Registrar usuarios', 'Usuarios', 1),
('Actualizar usuarios', 'Usuarios', 1),
('Cambiar estado usuarios', 'Usuarios', 1),
('Desbloquear usuarios', 'Usuarios', 1),
('Restablecer contrasenas', 'Usuarios', 1),
('Generar PDF', 'Colaboradores', 0),
('Editar mi perfil', 'Mi Perfil', 0),
('Cambiar mi contrasena', 'Mi Perfil', 0),
('Ver configuración', 'Sistema', 0);

-- Asignación por nombre, sin depender de IDs autoincrementales.
INSERT INTO dbo.permisos_rol (id_rol, id_permiso)
SELECT r.id_rol, p.id_permiso
FROM dbo.roles r CROSS JOIN dbo.permisos p
WHERE r.rol = 'Administrador'
   OR (r.rol = 'Operador' AND p.permiso IN
       ('Ver colaboradores', 'Registrar colaboradores',
        'Actualizar colaboradores', 'Realizar búsquedas'))
   OR (p.permiso IN ('Editar mi perfil', 'Cambiar mi contrasena')
       AND r.rol IN ('Operador', 'Colaborador'));

INSERT INTO tipos_accion (tipo_accion, categoria) VALUES 
('Ingreso', 'Colaboradores'),
('Actualización', 'Colaboradores'),
('Registro de colaborador', 'Colaboradores'),
('Actualización de colaborador', 'Colaboradores'),
('Cambio de estado', 'Colaboradores'),
('Eliminación', 'Colaboradores'),
('Búsqueda', 'Búsquedas'),
('Inicio de sesión', 'Sesiones'),
('Gestión de usuarios', 'Usuarios'),
('Creación', 'Usuarios'),
('Actualización', 'Usuarios'),
('Cambio de estado', 'Usuarios'),
('Desbloqueo', 'Usuarios'),
('Restablecimiento', 'Usuarios'),
('Eliminación', 'Usuarios'),
('Cierre de sesión', 'Sesiones'),
('Intento de acceso fallido', 'Seguridad'),
('Cuenta bloqueada temporalmente', 'Seguridad'),
('Acceso a cuenta bloqueada', 'Seguridad'),
('Solicitud de recuperación', 'Seguridad'),
('PIN enviado', 'Seguridad'),
('PIN reenviado', 'Seguridad'),
('PIN incorrecto', 'Seguridad'),
('Intentos de PIN agotados', 'Seguridad'),
('PIN vencido', 'Seguridad'),
('PIN verificado', 'Seguridad'),
('Contraseña restablecida', 'Seguridad'),
('Cambio obligatorio de contraseña', 'Seguridad'),
('Cuenta bloqueada permanentemente', 'Seguridad'),
('Cuenta desbloqueada por administrador', 'Seguridad'),
('Gestión de catálogos', 'Sistema'),
('Actualización de perfil', 'Sistema'),
('Vinculación de colaborador', 'Sistema');

INSERT INTO configuraciones (clave, valor, categoria, descripcion) VALUES 
('smtp_servidor', 'smtp.gmail.com', 'Correo', 'Servidor SMTP'),
('smtp_puerto', '587', 'Correo', 'Puerto SMTP'),
('correo_remitente', 'ebthxx@gmail.com', 'Correo', 'Correo que envia los PIN'),
('clave_aplicacion', 'zrwxresugaizpcom', 'Correo', 'Clave de aplicacion'),
('pin_vencimiento_min', '10', 'Correo', 'Minutos de vigencia del PIN'),
('pin_intentos_max', '3', 'Correo', 'Intentos permitidos para el PIN'),
('pass_longitud_minima', '8', 'Seguridad', 'Longitud minima de la contraseña'),
('pass_exigir_complejidad', '1', 'Seguridad', 'Mayuscula, numero y simbolo'),
('pass_cambio_primer_ingreso', '1', 'Seguridad', 'Pedir cambio de contraseña en el primer ingreso'),
('sesion_inactividad_activa', '1', 'Seguridad', 'Cerrar sesion por inactividad'),
('sesion_inactividad_min', '15', 'Seguridad', 'Minutos de inactividad'),
('bloqueo_activo', '1', 'Seguridad', 'Bloquear usuario tras intentos fallidos'),
('bloqueo_intentos_max', '5', 'Seguridad', 'Intentos fallidos antes de bloquear'),
('bloqueo_minutos', '5', 'Seguridad', 'Minutos de bloqueo'),
('respaldo_carpeta', 'C:\Respaldos\Staffly', 'Respaldo', 'Carpeta de respaldos'),
('respaldo_automatico', '1', 'Respaldo', 'Respaldo automatico'),
('respaldo_frecuencia', 'Cada día, 8:00 a. m.', 'Respaldo', 'Frecuencia del respaldo'),
('notif_ingreso_colab', '1', 'Notificaciones', 'Ingreso de colaboradores'),
('notif_actualizacion_colab', '1', 'Notificaciones', 'Actualizacion de colaboradores'),
('notif_cambio_estado', '1', 'Notificaciones', 'Cambio de estado'),
('notif_solicitud_pass', '1', 'Notificaciones', 'Solicitudes de contraseña'),
('notif_nuevos_usuarios', '1', 'Notificaciones', 'Nuevos usuarios'),
('notif_avisos_emergentes', '1', 'Notificaciones', 'Mostrar avisos emergentes'),
('notif_sonido', '0', 'Notificaciones', 'Sonido de notificacion'),
('primer_uso_completado', '0', 'Sistema', '1 cuando termina el asistente inicial'),
('version_app', '1.0.0', 'Sistema', 'Version de Staffly');

PRINT 'Base de datos staffy creada con esquema unificado.';

-- ==========================================================
-- PROCEDIMIENTOS DE ESTADO
-- IMPORTANTE: no autentican administradores. No conceder EXECUTE
-- a usuarios de aplicación. El modelo C# ya hace autorización,
-- auditoría y transacción de manera independiente.
-- ==========================================================
GO
CREATE OR ALTER PROCEDURE dbo.sp_DarDeBajaColaborador
    @IdColaborador INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.colaboradores WITH (UPDLOCK, HOLDLOCK)
            WHERE id_colaborador=@IdColaborador AND id_estado_colaborador=1
        ) THROW 50001, 'El colaborador no existe o ya está inactivo.', 1;
        -- Proteger al último administrador activo.
        IF EXISTS (
            SELECT 1 FROM dbo.usuarios
            WHERE id_colaborador=@IdColaborador AND id_rol=1 AND id_estado_usuario=1
        ) AND (
            SELECT COUNT(*) FROM dbo.usuarios u
            WHERE u.id_rol=1 AND u.id_estado_usuario=1
              AND (u.id_colaborador IS NULL OR EXISTS (
                  SELECT 1 FROM dbo.colaboradores c
                  WHERE c.id_colaborador=u.id_colaborador AND c.id_estado_colaborador=1
              ))
        ) <= 1
            THROW 50002, 'No se puede dar de baja al último administrador activo.', 1;
        UPDATE dbo.colaboradores SET id_estado_colaborador=2, fecha_baja=GETDATE()
        WHERE id_colaborador=@IdColaborador;
        UPDATE dbo.usuarios SET id_estado_usuario=2
        WHERE id_colaborador=@IdColaborador;
        UPDATE s SET fin=GETDATE() FROM dbo.sesiones s
        JOIN dbo.usuarios u ON u.id_usuario=s.id_usuario
        WHERE u.id_colaborador=@IdColaborador AND s.fin IS NULL;
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
CREATE OR ALTER PROCEDURE dbo.sp_ReactivarColaborador
    @IdColaborador INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (
            SELECT 1 FROM dbo.colaboradores WITH (UPDLOCK, HOLDLOCK)
            WHERE id_colaborador=@IdColaborador AND id_estado_colaborador=2
        ) THROW 50001, 'El colaborador no existe o no está inactivo.', 1;
        UPDATE dbo.colaboradores SET id_estado_colaborador=1, fecha_baja=NULL
        WHERE id_colaborador=@IdColaborador;
        -- La cuenta de usuario permanece inactiva.
        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT>0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END;
GO
-- Los procedimientos heredados no generan actividades por sí solos.
-- Bloqueados para PUBLIC para impedir cambios sin auditoría desde la aplicación.
DENY EXECUTE ON OBJECT::dbo.sp_DarDeBajaColaborador TO PUBLIC;
DENY EXECUTE ON OBJECT::dbo.sp_ReactivarColaborador TO PUBLIC;
GO
