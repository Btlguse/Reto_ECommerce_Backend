-- =============================================
-- ESQUEMA PARA E-COMMERCE ESTILO BANCA
-- =============================================

-- 1. Tablas de seguridad (sin dependencias)
CREATE TABLE IF NOT EXISTS sc_rol (
    id_rol SERIAL PRIMARY KEY,
    nombre VARCHAR(50) NOT NULL UNIQUE,
    descripcion TEXT
);

CREATE TABLE IF NOT EXISTS sc_usuario (
    id_usuario SERIAL PRIMARY KEY,
    nombre_usuario VARCHAR(50) NOT NULL UNIQUE,
    id_rol INTEGER NOT NULL,
    es_activo BOOLEAN DEFAULT TRUE,
    fe_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_usuario_rol FOREIGN KEY (id_rol) REFERENCES sc_rol(id_rol) ON DELETE RESTRICT
);

-- 2. Clientes
CREATE TABLE IF NOT EXISTS gn_cliente (
    id_cliente SERIAL PRIMARY KEY,
    nombres VARCHAR(100) NOT NULL,
    apellidos VARCHAR(100) NOT NULL,
    correo VARCHAR(100) NOT NULL UNIQUE,
    telefono VARCHAR(20),
    direccion TEXT,
    identificacion VARCHAR(20) NOT NULL UNIQUE,
    fe_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    es_activo BOOLEAN DEFAULT TRUE
);

-- 3. Productos
CREATE TABLE IF NOT EXISTS pr_categoria (
    id_categoria SERIAL PRIMARY KEY,
    nombre VARCHAR(100) NOT NULL UNIQUE,
    descripcion TEXT,
    es_activo BOOLEAN DEFAULT TRUE
);

CREATE TABLE IF NOT EXISTS pr_producto (
    id_producto SERIAL PRIMARY KEY,
    nombre VARCHAR(200) NOT NULL,
    descripcion TEXT,
    precio NUMERIC(12,2) NOT NULL CHECK (precio >= 0),
    stock INTEGER NOT NULL CHECK (stock >= 0),
    id_categoria INTEGER NOT NULL,
    codigo_sku VARCHAR(50) NOT NULL UNIQUE,
    es_activo BOOLEAN DEFAULT TRUE,
    fe_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_producto_categoria FOREIGN KEY (id_categoria) REFERENCES pr_categoria(id_categoria) ON DELETE RESTRICT
);

-- 4. Carrito de compras
CREATE TABLE IF NOT EXISTS tr_carrito (
    id_carrito SERIAL PRIMARY KEY,
    id_cliente INTEGER NOT NULL,
    fe_creacion TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    es_activo BOOLEAN DEFAULT TRUE,
    CONSTRAINT fk_carrito_cliente FOREIGN KEY (id_cliente) REFERENCES gn_cliente(id_cliente) ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS tr_carrito_detalle (
    id_carrito_detalle SERIAL PRIMARY KEY,
    id_carrito INTEGER NOT NULL,
    id_producto INTEGER NOT NULL,
    cantidad INTEGER NOT NULL CHECK (cantidad > 0),
    precio_unitario NUMERIC(12,2) NOT NULL CHECK (precio_unitario >= 0),
    CONSTRAINT fk_carritodet_carrito FOREIGN KEY (id_carrito) REFERENCES tr_carrito(id_carrito) ON DELETE CASCADE,
    CONSTRAINT fk_carritodet_producto FOREIGN KEY (id_producto) REFERENCES pr_producto(id_producto) ON DELETE RESTRICT
);

-- 5. Órdenes
CREATE TABLE IF NOT EXISTS tr_orden (
    id_orden SERIAL PRIMARY KEY,
    codigo_orden VARCHAR(50) NOT NULL UNIQUE,
    id_cliente INTEGER NOT NULL,
    total NUMERIC(14,2) NOT NULL CHECK (total >= 0),
    estado VARCHAR(20) NOT NULL DEFAULT 'PENDIENTE',
    fe_orden TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT fk_orden_cliente FOREIGN KEY (id_cliente) REFERENCES gn_cliente(id_cliente) ON DELETE RESTRICT
);

CREATE TABLE IF NOT EXISTS tr_orden_detalle (
    id_orden_detalle SERIAL PRIMARY KEY,
    id_orden INTEGER NOT NULL,
    id_producto INTEGER NOT NULL,
    cantidad INTEGER NOT NULL CHECK (cantidad > 0),
    precio_unitario NUMERIC(12,2) NOT NULL CHECK (precio_unitario >= 0),
    subtotal NUMERIC(14,2) GENERATED ALWAYS AS (cantidad * precio_unitario) STORED,
    CONSTRAINT fk_ordendet_orden FOREIGN KEY (id_orden) REFERENCES tr_orden(id_orden) ON DELETE CASCADE,
    CONSTRAINT fk_ordendet_producto FOREIGN KEY (id_producto) REFERENCES pr_producto(id_producto) ON DELETE RESTRICT
);

-- 6. Auditoría (estilo banca)
CREATE TABLE IF NOT EXISTS gn_auditoria (
    id_auditoria SERIAL PRIMARY KEY,
    tabla VARCHAR(100) NOT NULL,
    accion VARCHAR(20) NOT NULL,
    registro_id INTEGER NOT NULL,
    datos_anteriores JSONB,
    datos_nuevos JSONB,
    usuario VARCHAR(100) NOT NULL,
    fe_evento TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- =============================================
-- ÍNDICES RECOMENDADOS PARA RENDIMIENTO
-- =============================================
CREATE INDEX idx_usuario_rol ON sc_usuario(id_rol);
CREATE INDEX idx_producto_categoria ON pr_producto(id_categoria);
CREATE INDEX idx_carrito_cliente ON tr_carrito(id_cliente);
CREATE INDEX idx_carritodet_carrito ON tr_carrito_detalle(id_carrito);
CREATE INDEX idx_carritodet_producto ON tr_carrito_detalle(id_producto);
CREATE INDEX idx_orden_cliente ON tr_orden(id_cliente);
CREATE INDEX idx_ordendet_orden ON tr_orden_detalle(id_orden);
CREATE INDEX idx_ordendet_producto ON tr_orden_detalle(id_producto);
CREATE INDEX idx_auditoria_tabla_fecha ON gn_auditoria(tabla, fe_evento);
