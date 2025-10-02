# WCF Service Orders - Servicio de Órdenes de Compra

## 📋 Resumen

Este proyecto es una implementación completa de un **servicio WCF (Windows Communication Foundation)** desarrollado en .NET Framework 4.8.1 que simula la creación y registro de órdenes de compra. El sistema está compuesto por dos componentes principales:

- **WcfServiceOrders**: Servicio web que expone el método `RegistrarOrden` para procesar órdenes de compra
- **ConsoleClientWcf**: Cliente de consola que consume el servicio WCF para enviar órdenes con múltiples detalles

### Funcionalidad Principal
- ✅ **Registro de Órdenes**: Creación de órdenes con información completa (cliente, fecha, detalles)
- ✅ **Procesamiento de Detalles**: Manejo de múltiples artículos por orden con cantidades y precios
- ✅ **Validación de Datos**: Verificación de campos obligatorios y consistencia de datos
- ✅ **Logging Detallado**: Registro completo del proceso para debugging y auditoría
- ✅ **Simulación Realista**: Generación de órdenes con datos de prueba representativos

## 🚀 Ejecución

### Prerequisitos

**Visual Studio 2017** es requerido para ejecutar este proyecto. Si no lo tienes instalado:

📥 **[Descargar Visual Studio 2017 Community](https://docs.microsoft.com/en-us/visualstudio/releasenotes/vs2017-relnotes)**

> **Nota**: Visual Studio 2017 incluye todas las herramientas necesarias para desarrollar aplicaciones .NET Framework 4.8.1 y WCF.

### Pasos de Ejecución

#### 1. Abrir la Solución
```bash
# Navegar al directorio del proyecto
cd c:\Code\Evalutation\OrdenesCompra\Legacy\WcfServiceOrders

# Abrir la solución en Visual Studio 2017
start WcfServiceOrders.sln
```

#### 2. Configurar el Proyecto de Inicio
1. En **Solution Explorer**, clic derecho en `WcfServiceOrders`
2. Seleccionar **"Set as StartUp Project"**
3. Presionar **F5** o **Ctrl+F5** para ejecutar

#### 3. Verificar el Servicio
- Visual Studio iniciará IIS Express automáticamente
- El servicio estará disponible en: `http://localhost:57470/svrOrden.svc`
- Verificar WSDL en: `http://localhost:57470/svrOrden.svc?wsdl`

#### 4. Ejecutar el Cliente
1. Clic derecho en `ConsoleClientWcf` → **"Set as StartUp Project"**
2. Presionar **F5** para ejecutar el cliente
3. Seleccionar opción de configuración (App.config o programática)
4. El cliente enviará automáticamente una orden de prueba

### Modo de Desarrollo Simultáneo
Para ejecutar ambos proyectos simultáneamente:
1. Clic derecho en la **Solution** → **Properties**
2. Seleccionar **"Multiple startup projects"**
3. Configurar ambos proyectos como **"Start"**

## 🏗️ Arquitectura

### Estructura del Proyecto

```
WcfServiceOrders/                    # 🏗️ Proyecto Principal del Servicio WCF
├── WcfServiceOrders/               # 📁 Código del Servicio
│   ├── svrOrden.svc                # 🌐 Endpoint del servicio WCF
│   ├── svrOrden.svc.cs             # 💻 Implementación del servicio
│   ├── IService1.cs                # 📋 Contrato de servicio (interfaces)
│   ├── Web.config                  # ⚙️ Configuración del servicio
│   ├── bin/                        # 📦 Ensamblados compilados
│   └── Properties/                 # 📄 Metadatos del ensamblado
│
├── ConsoleClientWcf/               # 🖥️ Proyecto Cliente de Consola
│   ├── Program.cs                  # 🚀 Aplicación principal del cliente
│   ├── App.config                  # ⚙️ Configuración del cliente WCF
│   ├── bin/                        # 📦 Ejecutables del cliente
│   └── Properties/                 # 📄 Metadatos del ensamblado
│
└── WcfServiceOrders.sln            # 📊 Archivo de solución Visual Studio
```

### Componentes del Servicio WCF

#### 🌐 **svrOrden.svc**
- **Propósito**: Punto de entrada HTTP para el servicio WCF
- **Función**: Define el endpoint y vincula con la implementación `svrOrden`
- **Hosting**: Hospedado en IIS Express en puerto 57470

#### 💻 **svrOrden.svc.cs**
- **Clase Principal**: `svrOrden : IService1`
- **Métodos Clave**:
  - `RegistrarOrden(Orden orden)`: Procesa órdenes de compra
  - `GetData()`: Método de prueba heredado
- **Características**:
  - Validación completa de datos de entrada
  - Logging detallado para debugging
  - Procesamiento de múltiples detalles por orden

#### 📋 **IService1.cs**
- **Contratos de Datos**:
  ```csharp
  [DataContract] public class Orden
  [DataContract] public class DetalleOrden  
  [DataContract] public class RespuestaRegistroOrden
  ```
- **Contratos de Servicio**: Define `RegistrarOrden` con decoradores WCF
- **Serialización**: Configurada para JSON/XML automático

#### ⚙️ **Web.config**
- **Configuración WCF**: BasicHttpBinding en puerto 57470
- **Servicios Registrados**: `WcfServiceOrders.svrOrden`
- **Comportamientos**: Debug habilitado, metadata exchange configurado

### Componentes del Cliente

#### 🚀 **Program.cs**
- **Opciones de Configuración**:
  1. **App.config**: Configuración declarativa
  2. **Programática**: Configuración en código C#
- **Funcionalidades**:
  - Generación automática de órdenes de prueba
  - Conexión WCF con manejo de errores
  - Visualización de respuestas del servicio

#### ⚙️ **App.config**
- **Endpoint Configurado**: `http://localhost:57470/svrOrden.svc`
- **Binding**: BasicHttpBinding para máxima compatibilidad
- **Contrato**: Referencia a `ConsoleClientWcf.IService1`

### Patrones de Diseño Implementados

#### 🔄 **Service-Oriented Architecture (SOA)**
- Separación clara entre servicio y cliente
- Contratos bien definidos mediante interfaces
- Comunicación a través de protocolos estándar (HTTP/SOAP)

#### 📦 **Data Transfer Objects (DTO)**
- `Orden`, `DetalleOrden`, `RespuestaRegistroOrden`
- Serialización automática con `[DataContract]`
- Validación en el lado del servicio

#### 🏭 **Factory Pattern**
- Generación de clientes WCF
- Configuración flexible (App.config vs programática)

## 🛠️ Stack Tecnológico

### Framework y Plataforma
- **[.NET Framework 4.8.1](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net481)** - Plataforma de desarrollo
- **[Windows Communication Foundation (WCF)](https://docs.microsoft.com/en-us/dotnet/framework/wcf/)** - Framework de servicios web

### Herramientas de Desarrollo
- **[Visual Studio 2017](https://docs.microsoft.com/en-us/visualstudio/releasenotes/vs2017-relnotes)** - IDE de desarrollo
- **[IIS Express](https://docs.microsoft.com/en-us/iis/extensions/introduction-to-iis-express/)** - Servidor web para desarrollo
- **[MSBuild](https://docs.microsoft.com/en-us/visualstudio/msbuild/msbuild)** - Sistema de compilación

### Protocolos y Estándares
- **[SOAP](https://www.w3.org/TR/soap/)** - Protocolo de mensajería
- **[BasicHttpBinding](https://docs.microsoft.com/en-us/dotnet/api/system.servicemodel.basichttpbinding)** - Binding WCF para compatibilidad
- **[HTTP](https://tools.ietf.org/html/rfc7231)** - Protocolo de transporte

### Serialización y Contratos
- **[DataContract](https://docs.microsoft.com/en-us/dotnet/api/system.runtime.serialization.datacontractattribute)** - Serialización de objetos
- **[ServiceContract](https://docs.microsoft.com/en-us/dotnet/api/system.servicemodel.servicecontractattribute)** - Definición de servicios
- **[OperationContract](https://docs.microsoft.com/en-us/dotnet/api/system.servicemodel.operationcontractattribute)** - Definición de operaciones

### Referencias Útiles
- 📚 **[WCF Programming Guide](https://docs.microsoft.com/en-us/dotnet/framework/wcf/programming-guide/)**
- 🎯 **[WCF Samples and Tutorials](https://docs.microsoft.com/en-us/dotnet/framework/wcf/samples/)**
- 🔧 **[Troubleshooting WCF Applications](https://docs.microsoft.com/en-us/dotnet/framework/wcf/diagnostics/troubleshooting/)**
- 📖 **[.NET Framework 4.8 Documentation](https://docs.microsoft.com/en-us/dotnet/framework/)**

---

## 📝 Notas de Desarrollo

- **Puerto por defecto**: 57470 (configurable en Visual Studio)
- **Compilación**: Requiere .NET Framework 4.8.1 SDK
- **Compatibilidad**: Windows 7+ con .NET Framework instalado
- **Testing**: Cliente incluye datos de prueba representativos

## 🐛 Troubleshooting

**Problema**: "No se pudo encontrar el tipo 'WcfServiceOrders.svrOrden'"
**Solución**: Rebuild de la solución y reiniciar IIS Express

**Problema**: Puerto 57470 ocupado
**Solución**: Cambiar puerto en Properties del proyecto WcfServiceOrders