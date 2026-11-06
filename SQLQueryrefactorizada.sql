CREATE DATABASE stafflyy;
GO
USE stafflyy;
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
    tipo_accion VARCHAR(30) NOT NULL,
    categoria VARCHAR(20) NOT NULL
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
    foto IMAGE NULL,
    fecha_ingreso DATETIME NOT NULL DEFAULT GETDATE(),
    fecha_baja DATETIME NULL,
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
    id_departamento INT NULL,
    id_colaborador INT NOT NULL
);

CREATE TABLE experiencias (
    id_experiencia INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    cargo VARCHAR(80) NOT NULL,
    institucion VARCHAR(120) NOT NULL,
    anio_inicio INT NOT NULL,
    anio_fin INT NOT NULL,
    id_colaborador INT NOT NULL
);

CREATE TABLE habilidades (
    id_habilidad INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    habilidad VARCHAR(60) NOT NULL UNIQUE
);

CREATE TABLE habilidades_colaborador (
    id_habilidad_colaborador INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    id_colaborador INT NOT NULL,
    id_habilidad INT NOT NULL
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
    id_usuario INT NOT NULL,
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

CREATE TABLE respaldos (
    id_respaldo INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    nombre_archivo VARCHAR(150) NOT NULL,
    ruta VARCHAR(260) NOT NULL,
    tamano_mb DECIMAL(10,2) NULL,
    fecha_hora DATETIME NOT NULL DEFAULT GETDATE(),
    estado VARCHAR(10) NOT NULL,
    id_usuario INT NULL
);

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
ALTER TABLE formaciones ADD CONSTRAINT fk_departamentos_formaciones FOREIGN KEY (id_departamento) REFERENCES departamentos(id_departamento);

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

ALTER TABLE respaldos ADD CONSTRAINT fk_usuarios_respaldos FOREIGN KEY (id_usuario) REFERENCES usuarios(id_usuario);

-- ============================
-- DATOS INICIALES
-- ============================
INSERT INTO estado_colaboradores (estado_colaborador) VALUES ('Activo'), ('Inactivo');
INSERT INTO estado_usuarios (estado_usuario) VALUES ('Activo'), ('Inactivo'), ('Bloqueado');
INSERT INTO estado_solicitudes (estado_solicitud) VALUES ('Pendiente'), ('Atendida');
INSERT INTO tipo_referencias (tipo_referencia) VALUES ('Personal'), ('Laboral');
INSERT INTO categorias_notificacion (categoria) VALUES ('Colaboradores'), ('Usuarios'), ('Sistema');
INSERT INTO dominios (dominio) VALUES ('Básico'), ('Intermedio'), ('Avanzado');

INSERT INTO departamentos (departamento) VALUES 
('Tecnología'), ('Finanzas'), ('Marketing'), ('Recursos Humanos'), ('Operaciones'), ('Comercial');

INSERT INTO cargos (cargo) VALUES 
('Gerente'), ('Analista'), ('Desarrollador'), ('Asistente'), ('Supervisor');

INSERT INTO roles (rol, descripcion) VALUES 
('Administrador', 'Acceso a todo el sistema'),
('Operador', 'Ingresa, actualiza y busca hojas de vida');

INSERT INTO permisos (permiso, grupo, solo_administrador) VALUES 
('Ver colaboradores', 'Colaboradores', 0),
('Registrar colaboradores', 'Colaboradores', 0),
('Actualizar colaboradores', 'Colaboradores', 0),
('Dar de baja colaboradores', 'Colaboradores', 0),
('Realizar búsquedas', 'Búsquedas', 0),
('Ver historial de actividades', 'Sistema', 1),
('Gestionar usuarios', 'Sistema', 1),
('Configuración', 'Sistema', 1);

INSERT INTO permisos_rol (id_rol, id_permiso) VALUES 
(1,1),(1,2),(1,3),(1,4),(1,5),(1,6),(1,7),(1,8),
(2,1),(2,2),(2,3),(2,5);

INSERT INTO tipos_accion (tipo_accion, categoria) VALUES 
('Ingreso', 'Colaboradores'),
('Actualización', 'Colaboradores'),
('Cambio de estado', 'Colaboradores'),
('Búsqueda', 'Búsquedas'),
('Inicio de sesión', 'Sesiones'),
('Gestión de usuarios', 'Usuarios');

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
('bloqueo_minutos', '15', 'Seguridad', 'Minutos de bloqueo'),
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

PRINT '? Base de datos stafflyy creada exitosamente con estándares snake_case.';