# 🛒 Dinet Orders - Sistema de Gestión de Órdenes

## 📋 Resumen

**Dinet Orders** es un sistema moderno de gestión de órdenes de compra implementado como una API REST con **.NET 9**. La aplicación está diseñada para facilitar la gestión completa del ciclo de vida de las órdenes, desde su creación hasta su seguimiento y actualización.

### Funcionalidades Principales

- **🔐 Autenticación y Autorización**: Sistema de login seguro con JWT tokens y roles de usuario (Admin, Vendedor)
- **📦 Gestión de Órdenes**: CRUD completo para órdenes de compra con detalles de productos
- **👥 Gestión de Usuarios**: Autenticación basada en roles con diferentes niveles de acceso
- **🔍 Consultas Avanzadas**: Búsqueda y filtrado de órdenes con paginación
- **📊 API Documentada**: Documentación completa con Swagger/OpenAPI
- **🛡️ Seguridad**: Validación de datos con FluentValidation y manejo de errores centralizado

La aplicación permite a los usuarios autenticados crear, consultar, actualizar y eliminar órdenes de compra, con un sistema de permisos basado en roles que garantiza la seguridad y el control de acceso adecuado.

## 🚀 Ejecución

### Requisitos Previos

Antes de ejecutar la aplicación, asegúrate de tener instalados los siguientes componentes:

- **[.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)** - Framework principal
- **[SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads)** - Base de datos (puede ser SQL Server Express)
- **[Visual Studio 2022](https://visualstudio.microsoft.com/downloads/)** o **[Visual Studio Code](https://code.visualstudio.com/)** - IDE recomendado

### Configuración de la Base de Datos

1. **Configurar la cadena de conexión** en `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\MSSQLSERVER2019;Database=DinetDb;Trusted_Connection=SSPI;MultipleActiveResultSets=true;Trust Server Certificate=true"
  }
}
```

2. **Ejecutar las migraciones** para crear la base de datos:
```powershell
# Navegar al directorio del proyecto Web.Api
cd "Dinet.Orders.Web.Api"

# Crear y aplicar migraciones
dotnet ef migrations add InitialCreate --project ..\Dinet.Orders.Infrastructure
dotnet ef database update --project ..\Dinet.Orders.Infrastructure
```

### Comandos de Ejecución

#### Ejecución en Desarrollo
```powershell
# Navegar al directorio del proyecto
cd "Dinet.Orders.Web.Api"

# Restaurar dependencias
dotnet restore

# Ejecutar la aplicación con HTTPS (recomendado)
dotnet run --launch-profile https

# O ejecutar especificando las URLs directamente
dotnet run --urls "https://localhost:7186;http://localhost:5078"
```

#### Ejecución con Visual Studio
1. Abrir el archivo `Dinet.Orders.sln` en Visual Studio
2. Establecer `Dinet.Orders.Web.Api` como proyecto de inicio
3. Presionar `F5` o hacer clic en "Ejecutar"

#### Compilación para Producción
```powershell
# Compilar la solución
dotnet build --configuration Release

# Publicar la aplicación
dotnet publish --configuration Release --output ./publish
```

### Acceso a la Aplicación

Una vez ejecutada la aplicación, estará disponible en:
- **API**: `https://localhost:7186` (HTTPS - recomendado) o `http://localhost:5078` (HTTP)
- **Swagger UI**: `https://localhost:7186/swagger` - Documentación interactiva de la API

## 🏗️ Arquitectura

La aplicación está implementada siguiendo los principios de **Clean Architecture** y el patrón **CQRS (Command Query Responsibility Segregation)**, garantizando un código mantenible, testeable y escalable.

### Estructura del Proyecto

```
📁 Dinet.Orders/
├── 🌐 Dinet.Orders.Web.Api/          # Capa de Presentación
│   ├── Controllers/                   # Controladores de API
│   ├── Middleware/                    # Middlewares personalizados
│   ├── Models/                        # DTOs de la API
│   └── Services/                      # Servicios de la Web API
│
├── 📋 Dinet.Orders.Application/       # Capa de Aplicación
│   ├── Orders/
│   │   ├── Commands/                  # Comandos CQRS (Create, Update, Delete)
│   │   ├── Queries/                   # Consultas CQRS (Get, List)
│   │   └── DTOs/                      # Objetos de Transferencia de Datos
│   ├── Auth/                          # Autenticación y autorización
│   └── Common/                        # Interfaces y modelos comunes
│
├── 🏛️ Dinet.Orders.Domain/           # Capa de Dominio
│   ├── Entities/                      # Entidades del dominio (Order, User, OrderDetail)
│   ├── Events/                        # Eventos de dominio
│   ├── Exceptions/                    # Excepciones específicas del dominio
│   └── Interfaces/                    # Contratos del dominio
│
└── 💾 Dinet.Orders.Infrastructure/    # Capa de Infraestructura
    ├── Data/                          # Contexto de Entity Framework y Seeding
    ├── Repositories/                  # Implementación de repositorios
    └── Services/                      # Servicios de infraestructura
```

### Principios Aplicados

#### Clean Architecture
- **Separación de responsabilidades**: Cada capa tiene una responsabilidad específica
- **Inversión de dependencias**: Las capas externas dependen de las internas
- **Independencia de frameworks**: El dominio no depende de tecnologías específicas

#### CQRS (Command Query Responsibility Segregation)
- **Comandos**: Operaciones que modifican el estado (Create, Update, Delete)
- **Consultas**: Operaciones de solo lectura (Get, List)
- **Mediator Pattern**: Uso de MediatR para desacoplar controladores de la lógica de negocio

#### Patrones Implementados
- **Repository Pattern**: Abstracción del acceso a datos
- **Unit of Work**: Gestión de transacciones
- **Domain Events**: Comunicación entre agregados
- **Result Pattern**: Manejo de errores sin excepciones

### Tecnologías Utilizadas

- **Framework**: .NET 9
- **ORM**: Entity Framework Core 9
- **Base de Datos**: SQL Server
- **Autenticación**: JWT Bearer Tokens
- **Validación**: FluentValidation
- **Documentación**: Swagger/OpenAPI
- **Patrón Mediator**: MediatR
- **Mapeo**: AutoMapper

## 👤 Usuarios y Credenciales

El sistema incluye usuarios predefinidos creados automáticamente mediante el **Data Seeder** en la primera ejecución:

### Usuarios Disponibles

| Usuario | Contraseña | Rol | Descripción |
|---------|------------|-----|-------------|
| `admin` | `admin123` | **Admin** | Administrador con acceso completo al sistema |
| `vendedor1` | `vendedor123` | **Vendedor** | Vendedor con permisos para gestionar órdenes |
| `vendedor2` | `vendedor123` | **Vendedor** | Vendedor con permisos para gestionar órdenes |

### Roles y Permisos

#### 🔒 Admin
- Acceso completo a todas las funcionalidades
- Gestión de órdenes (crear, leer, actualizar, eliminar)
- Acceso a todas las consultas y reportes

#### 🛍️ Vendedor
- Gestión de órdenes (crear, leer, actualizar, eliminar)
- Acceso a consultas de órdenes
- Permisos limitados según la lógica de negocio

### Autenticación

Para autenticarse en el sistema:

1. **Realizar login** usando el endpoint `/api/Auth/login`:
```json
{
  "username": "admin",
  "password": "admin123"
}
```

2. **Obtener el token JWT** de la respuesta:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "username": "admin",
  "role": "Admin",
  "expiresAt": "2024-10-02T15:30:00Z"
}
```

3. **Usar el token** en las siguientes peticiones con el header:
```
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Configuración de Seguridad

- **Algoritmo de hash**: SHA256 con salt personalizado (`DinetSalt2024`)
- **Expiración de tokens**: 60 minutos (configurable)
- **Encriptación**: HMAC-SHA256 para JWT tokens

---

## 📞 Soporte

Para más información o soporte técnico, contacte a: **lvs1205@gmail.com**

---

**Dinet Orders** - Sistema moderno de gestión de órdenes con **.NET 9** 🚀