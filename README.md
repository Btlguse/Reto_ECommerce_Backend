# E-Commerce Backend - .NET 8 + PostgreSQL

Plataforma de e-commerce escalable con arquitectura Clean Architecture.

## Requisitos previos

- **.NET 8 SDK** - [Descargar](https://dotnet.microsoft.com/download/dotnet/8.0)
- **PostgreSQL 15+** - [Descargar](https://www.postgresql.org/download/)
- **Docker** (opcional, para containerización)
- **Visual Studio 2022+** o **Visual Studio Code**

## Configuración Inicial

### 1. Clonar el repositorio

```bash
git clone <repositorio>
cd Reto_ECommerce_Backend
```

### 2. Configurar Variables de Entorno

#### Opción A: Usando archivo `.env` (Recomendado para desarrollo local)

1. Copiar el archivo `.env.example` a `.env`:
   ```bash
   cp .env.example .env
   ```

2. Editar `.env` con tus valores:
   ```env
   # Base de datos PostgreSQL
   ConnectionStrings__DefaultConnection=Host=localhost;Database=EcommerceDB;Username=postgres;Password=tu_password_real

   # JWT - CAMBIA ESTO EN PRODUCCIÓN
   Jwt__Key=TuClaveSuperSecretaDeAlMenos32CaracteresParaJWT

   # Entorno
   ASPNETCORE_ENVIRONMENT=Development
   ```

#### Opción B: Usando `appsettings.Development.json`

1. Copiar:
   ```bash
   cp ECommerce.API/appsettings.Development.example.json ECommerce.API/appsettings.Development.json
   ```

2. Editar con tus valores (solo para desarrollo local)

**⚠️ IMPORTANTE:** No hacer commit de `.env` o `appsettings.Development.json` (están en `.gitignore`)

### 3. Crear base de datos PostgreSQL

#### Opción A: Usando Docker Compose (Recomendado)

```bash
docker-compose up -d
```

Esto levantará PostgreSQL automáticamente con el archivo de inicialización.

#### Opción B: PostgreSQL local

Asegúrate que PostgreSQL esté corriendo y crea la base de datos:

```sql
CREATE DATABASE EcommerceDB;
```

### 4. Restaurar dependencias

```bash
dotnet restore
```

### 5. Ejecutar migraciones (si aplica)

```bash
dotnet ef database update --project ECommerce.Infrastructure --startup-project ECommerce.API
```

O ejecutar el script SQL directamente:

```bash
psql -U postgres -d EcommerceDB -f Ecommerce_tablas_db.sql
```

### 6. Ejecutar la aplicación

```bash
cd ECommerce.API
dotnet run
```

La API estará disponible en: `http://localhost:5000`

Swagger: `http://localhost:5000/swagger`

## Estructura del Proyecto

```
Reto_ECommerce_Backend/
├── ECommerce.API/           # Capa de presentación
├── ECommerce.Application/   # Lógica de aplicación, DTOs, Validaciones
├── ECommerce.Domain/        # Modelos de dominio, Entidades
├── ECommerce.Infrastructure/# DbContext, Repositorios, Implementaciones
├── .env.example             # Variables de entorno (ejemplo)
├── docker-compose.yml       # Orquestación de contenedores
└── Ecommerce_tablas_db.sql  # Script SQL de base de datos
```

## Variables de Entorno Requeridas

| Variable | Descripción | Ejemplo |
|----------|-------------|---------|
| `ConnectionStrings__DefaultConnection` | Cadena de conexión PostgreSQL | `Host=localhost;Database=EcommerceDB;Username=postgres;Password=pass` |
| `Jwt__Key` | Clave secreta para JWT (min. 32 caracteres) | `MiClaveSuperSecretaDeAlMenos32Caracteres` |
| `Jwt__Issuer` | Emisor del token JWT | `EcommerceAPI` |
| `Jwt__Audience` | Audiencia del token JWT | `EcommerceFrontend` |
| `Jwt__ExpiresInMinutes` | Minutos antes de expirar el token | `60` |
| `ASPNETCORE_ENVIRONMENT` | Ambiente (Development, Staging, Production) | `Development` |

## Docker

### Levantar todo con Docker Compose

```bash
docker-compose up -d --build
```

**Servicios:**
- **Backend API:** `http://localhost:5000`
- **PostgreSQL:** `localhost:5432`

### Parar servicios

```bash
docker-compose down
```

## Seguridad en Producción

⚠️ **Importante:**

1. **Cambiar la JWT Key:** Generar una clave segura de al menos 32 caracteres
   ```bash
   # Generar clave segura
   openssl rand -base64 32
   ```

2. **Variables sensibles:** Usar Docker Secrets, AWS Secrets Manager, Azure Key Vault, etc.

3. **Conexión a BD:** Usar contraseña fuerte y acceso restringido

4. **CORS:** Configurar solo los orígenes permitidos

5. **HTTPS:** Siempre en producción

## Comandos Útiles

```bash
# Restaurar paquetes NuGet
dotnet restore

# Compilar la solución
dotnet build

# Ejecutar tests
dotnet test

# Publicar para producción
dotnet publish -c Release

# Limpiar archivos compilados
dotnet clean
```

## API Endpoints (Ejemplos)

### Autenticación
- `POST /api/auth/register` - Registro
- `POST /api/auth/login` - Login
- `POST /api/auth/refresh` - Renovar token

### Productos
- `GET /api/productos` - Listar productos
- `GET /api/productos/{id}` - Obtener producto
- `POST /api/productos` - Crear (Admin)
- `PUT /api/productos/{id}` - Actualizar (Admin)
- `DELETE /api/productos/{id}` - Eliminar (Admin)

## Documentación API

Acceder a Swagger UI en `http://localhost:5000/swagger` para explorar todos los endpoints.

## Solución de Problemas

### Error: "No se puede conectar a la base de datos"
- Verificar que PostgreSQL esté corriendo
- Revisar la `ConnectionString` en `.env`
- Verificar credenciales de acceso

### Error: "Archivo .env no encontrado"
- Asegurar que `.env` existe en la raíz del proyecto (`ECommerce.API`)
- O copiar desde `.env.example`

### Puerto 5000 ya en uso
```bash
# Cambiar puerto en Program.cs o variable de entorno
dotnet run -- urls http://localhost:5001
```

## Contribuir

1. Crear rama: `git checkout -b feature/nueva-funcionalidad`
2. Commit: `git commit -m 'Agregar nueva funcionalidad'`
3. Push: `git push origin feature/nueva-funcionalidad`
4. Pull Request

## Licencia

Proyecto educativo - Reto Técnico Senior E-Commerce

---

**Última actualización:** Abril 2026
