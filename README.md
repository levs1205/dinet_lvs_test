# 🛒 Sistema de Gestión de Órdenes de Compra

## 👨‍💻 Acerca de mi

¡Hola! Soy **Lincoln Villanueva**, un Desarrollador Full Stack apasionado por la tecnología y con muchas ganas de aprender y mejorar continuamente. Mi enfoque se centra en desarrollar soluciones funcionales y escalables utilizando las mejores prácticas de desarrollo.

### 📞 Información de Contacto
- **📧 Email:** [lvs1205@gmail.com](mailto:lvs1205@gmail.com)
- **📱 Celular:** 969670765

Este proyecto representa mi compromiso con el desarrollo de software de calidad, aplicando arquitecturas modernas y tecnologías actuales para resolver problemas del mundo real.

---

## 📁 Carpetas

El proyecto está organizado en tres carpetas principales, cada una con un propósito específico:

### 🌐 **Backend**
- **Descripción:** Backend de la aplicación web principal
- **Tecnología:** .NET 9 API REST con arquitectura Clean Architecture y patrón CQRS
- **Funcionalidad:** Gestión completa de órdenes de compra con autenticación JWT, roles de usuario y documentación Swagger
- **Base de datos:** SQL Server con Entity Framework Core

### 🎨 **Frontend**
- **Descripción:** Frontend de la aplicación web principal
- **Tecnología:** React 18 + TypeScript + Material-UI + Vite
- **Funcionalidad:** Interfaz moderna y responsiva para la gestión de órdenes con autenticación, formularios dinámicos y filtros avanzados
- **Características:** PWA-ready, diseño responsive y experiencia de usuario optimizada

### 🏛️ **Legacy**
- **Descripción:** Aplicaciones de simulación con tecnologías heredadas
- **Contenido:**
  - **WcfServiceOrders:** Servicio WCF (.NET Framework 4.8.1) que simula el registro de órdenes de compra
  - **WindowsServiceOrders:** Servicio de Windows que simula el procesamiento automático de órdenes cada 30 segundos

---

## 🚀 Ejecución

> **Importante:** Cada carpeta contiene su propio README específico con instrucciones detalladas de ejecución. Este es un resumen para facilitar el inicio rápido.

### 🌐 Aplicación Web Completa (Backend + Frontend)

Para la funcionalidad completa del sistema, **Backend y Frontend deben ejecutarse en conjunto**:

#### 1. **Backend (API)**
```powershell
# Navegar al directorio del Backend
cd Backend\Dinet.Orders.Web.Api

# Restaurar dependencias
dotnet restore

# Aplicar migraciones (primera vez)
dotnet ef database update --project ..\Dinet.Orders.Infrastructure

# Ejecutar la API
dotnet run --launch-profile https
```
- **URL:** https://localhost:7186
- **Swagger:** https://localhost:7186/swagger
- **Credenciales de prueba:** admin/admin123, vendedor1/vendedor123

#### 2. **Frontend (React)**
```powershell
# Navegar al directorio del Frontend (nueva terminal)
cd Frontend

# Instalar dependencias (primera vez)
npm install

# Ejecutar en modo desarrollo
npm run dev
```
- **URL:** http://localhost:5173

### 🏛️ Aplicaciones Legacy (Independientes)

#### **WCF Service Orders**
```powershell
# Abrir en Visual Studio 2017
cd Legacy\WcfServiceOrders
start WcfServiceOrders.sln

# Establecer WcfServiceOrders como proyecto de inicio y ejecutar (F5)
# URL del servicio: http://localhost:57470/svrOrden.svc
```

#### **Windows Service Orders**
```powershell
# Abrir en Visual Studio 2019
cd Legacy\WindowsServiceOrders
start WindowsServiceOrders.sln

# Ejecutar en modo simulación (F5) o usar test_service.bat
```

### 📋 Requisitos Previos

- **.NET 9 SDK** (para Backend)
- **Node.js 18+ y npm** (para Frontend)
- **SQL Server** (LocalDB funciona)
- **Visual Studio 2017** (para WCF)
- **Visual Studio 2019** (para Windows Service)

---

## 📝 Notas Aclaratorias

### 🎯 Propósito del Proyecto
Este sistema fue desarrollado como parte de una **evaluación técnica**, con el objetivo de demostrar competencias en:
- Desarrollo Full Stack moderno (React + .NET)
- Arquitecturas limpias y patrones de diseño
- Tecnologías heredadas (WCF, Windows Services)
- Integración y documentación de sistemas

### 🤖 Uso de Inteligencia Artificial
Durante el desarrollo se utilizó **Inteligencia Artificial como herramienta de apoyo** bajo mi supervisión directa, manteniendo siempre el control sobre:
- ✅ **Arquitectura y decisiones técnicas**
- ✅ **Lógica de negocio y funcionalidad**
- ✅ **Calidad del código y mejores prácticas**
- ✅ **Testing y validación de funcionalidades**

### 🚀 Priorización de la Funcionalidad
Se priorizó **la funcionalidad completa y la entrega en tiempo** sobre perfeccionismos técnicos menores, asegurando que todas las características solicitadas funcionen correctamente y el sistema sea completamente operativo.

### 🛠️ Enfoque de Desarrollo
- **Clean Architecture** en el Backend para escalabilidad
- **Responsive Design** en el Frontend para accesibilidad
- **Documentación completa** para facilitar mantenimiento
- **Separation of Concerns** en toda la solución

---

<div align="center">
  
**🚀 Desarrollado por Lincoln Villanueva**  
*Comprometido con la excelencia en el desarrollo de software*

📧 **lvs1205@gmail.com** | 📱 **969670765**

</div>