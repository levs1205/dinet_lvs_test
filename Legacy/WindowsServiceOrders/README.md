# Windows Service Orders - Simulador de Procesamiento de Órdenes

## 📋 Resumen

Este proyecto es un **Windows Service simulado** desarrollado en **.NET Framework 4.8.1** que demuestra el procesamiento automático de órdenes de compra. La aplicación simula un servicio de Windows que ejecuta tareas de actualización de órdenes cada 30 segundos, marcándolas como "procesadas" de manera automática.

### ¿Qué logra funcionalmente?

- **Simulación de procesamiento**: Emula un entorno real de procesamiento de órdenes sin requerir base de datos
- **Ejecución periódica**: Procesa órdenes automáticamente cada 30 segundos usando un Timer
- **Gestión de estados**: Cambia el estado de las órdenes de "pendiente" a "procesada"
- **Logging detallado**: Proporciona trazabilidad completa de todas las operaciones
- **Flexibilidad de ejecución**: Puede ejecutarse como aplicación de consola (modo simulación) o como servicio de Windows real

El objetivo principal es demostrar patrones de desarrollo para servicios de Windows que realizan tareas de fondo de manera periódica, ideal para sistemas de procesamiento de órdenes, sincronización de datos, o cualquier tarea automatizada.

---

## 🚀 Ejecución

### Requisitos Previos

**Recomendamos instalar Visual Studio 2019** para el desarrollo y depuración:
- **Descarga**: [Visual Studio 2019 Community](https://visualstudio.microsoft.com/vs/older-downloads/) (Gratis)
- **Versión mínima**: Visual Studio 2019 16.0 o superior
- **Workload requerido**: .NET desktop development

### Opción 1: Ejecutar desde Visual Studio 2019

1. **Abrir el proyecto**:
   ```
   Archivo → Abrir → Proyecto/Solución → Seleccionar WindowsServiceOrders.sln
   ```

2. **Configurar como proyecto de inicio**:
   - Click derecho en "WindowsServiceOrders" en el Solution Explorer
   - Seleccionar "Establecer como proyecto de inicio"

3. **Ejecutar en modo Debug**:
   - Presionar **F5** o Click en "Iniciar"
   - La aplicación se ejecutará en modo simulación (consola)

4. **Para salir**:
   - Escribir `q` y presionar Enter en la consola

### Opción 2: Ejecutar usando el Batch de Prueba

1. **Ubicar el archivo de prueba**:
   ```
   WindowsServiceOrders\test_service.bat
   ```

2. **Ejecutar**:
   - Doble click en `test_service.bat`
   - O desde línea de comandos: `test_service.bat`

3. **Seguir las instrucciones en pantalla**:
   - El servicio iniciará automáticamente
   - Escribir `q` y presionar Enter para salir

### Opción 3: Ejecutar desde Línea de Comandos

```bash
# Compilar el proyecto
cd WindowsServiceOrders
dotnet build

# Ejecutar el servicio
cd WindowsServiceOrders\bin\Debug
WindowsServiceOrders.exe
```

---

## 🏗️ Arquitectura del Proyecto

El proyecto sigue una arquitectura simple pero efectiva para un Windows Service, organizado de la siguiente manera:

### Estructura de Carpetas y Archivos

```
WindowsServiceOrders/
├── 📁 WindowsServiceOrders/           # Proyecto principal
│   ├── 📄 Program.cs                  # Punto de entrada de la aplicación
│   ├── 📄 Service1.cs                 # Lógica principal del servicio
│   ├── 📄 Service1.Designer.cs        # Diseñador del servicio (generado)
│   ├── 📄 Order.cs                    # Modelo de datos para órdenes
│   ├── 📄 App.config                  # Configuración de la aplicación
│   ├── 📄 WindowsServiceOrders.csproj # Archivo del proyecto
│   ├── 📁 Properties/                 # Metadatos del ensamblado
│   │   └── 📄 AssemblyInfo.cs         # Información del ensamblado
│   ├── 📁 bin/                        # Archivos compilados
│   │   └── 📁 Debug/                  # Compilación en modo Debug
│   │       ├── 📄 WindowsServiceOrders.exe     # Ejecutable principal
│   │       ├── 📄 WindowsServiceOrders.exe.config # Configuración runtime
│   │       └── 📄 WindowsServiceOrders.pdb     # Símbolos de depuración
│   └── 📁 obj/                        # Archivos temporales de compilación
├── 📄 WindowsServiceOrders.sln        # Archivo de solución
├── 📄 test_service.bat                # Script de prueba rápida
└── 📄 README.md                       # Documentación del proyecto
```

### Descripción de Componentes Principales

#### 🎯 **Program.cs**
- **Propósito**: Punto de entrada principal de la aplicación
- **Funcionalidad**: 
  - Detecta si se ejecuta en modo interactivo (consola) o como servicio
  - Maneja la lógica de inicialización para ambos modos
  - Controla la entrada del usuario para salir de la aplicación

#### ⚙️ **Service1.cs**
- **Propósito**: Contiene toda la lógica del servicio de Windows
- **Componentes**:
  - `Timer` para ejecución periódica cada 30 segundos
  - Métodos `OnStart()` y `OnStop()` para el ciclo de vida del servicio
  - Métodos públicos para modo consola (`StartConsoleMode`, `StopConsoleMode`)
  - Lógica de procesamiento de órdenes y logging

#### 📦 **Order.cs**
- **Propósito**: Modelo de datos que representa una orden de compra
- **Propiedades**:
  - `Id`, `ProductName`, `Quantity`, `Price`
  - `CreatedDate`, `IsProcessed`, `ProcessedDate`
- **Métodos**: `MarkAsProcessed()`, `ToString()`

#### 📋 **Service1.Designer.cs**
- **Propósito**: Archivo generado automáticamente por Visual Studio
- **Contenido**: Configuración del diseñador para el componente del servicio

#### ⚙️ **App.config**
- **Propósito**: Configuración de runtime de la aplicación
- **Configuraciones**: Framework target, configuraciones de startup

### Patrones de Diseño Utilizados

1. **Service Pattern**: Implementación estándar de Windows Service
2. **Timer Pattern**: Uso de `System.Timers.Timer` para ejecución periódica
3. **State Pattern**: Gestión de estados de las órdenes (pendiente/procesada)
4. **Logging Pattern**: Registro centralizado de eventos y operaciones

---

## 🛠️ Stack Tecnológico

### Tecnologías Principales

| Tecnología | Versión | Descripción | Referencia |
|------------|---------|-------------|------------|
| **.NET Framework** | 4.8.1 | Framework de desarrollo principal | [Documentación oficial](https://docs.microsoft.com/en-us/dotnet/framework/) |
| **C#** | 7.3 | Lenguaje de programación | [Guía de C#](https://docs.microsoft.com/en-us/dotnet/csharp/) |
| **Visual Studio** | 2019 | IDE de desarrollo | [Descargar VS 2019](https://visualstudio.microsoft.com/vs/older-downloads/) |

### Librerías y Namespaces Utilizados

| Namespace | Propósito | Documentación |
|-----------|-----------|---------------|
| `System.ServiceProcess` | Funcionalidad de Windows Services | [ServiceBase Class](https://docs.microsoft.com/en-us/dotnet/api/system.serviceprocess.servicebase) |
| `System.Timers` | Ejecución periódica con Timer | [Timer Class](https://docs.microsoft.com/en-us/dotnet/api/system.timers.timer) |
| `System.Diagnostics` | Logging en Event Log | [EventLog Class](https://docs.microsoft.com/en-us/dotnet/api/system.diagnostics.eventlog) |
| `System.Linq` | Consultas y filtrado de datos | [LINQ Documentation](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/) |

### Herramientas de Desarrollo

- **MSBuild**: Sistema de compilación integrado
- **NuGet**: Gestor de paquetes (no se utilizan paquetes externos en este proyecto)
- **IntelliSense**: Autocompletado y ayuda contextual
- **Debugger**: Depuración integrada de Visual Studio

### Referencias Adicionales

- [Creating Windows Services](https://docs.microsoft.com/en-us/dotnet/framework/windows-services/introduction-to-windows-service-applications)
- [Timer-based Services](https://docs.microsoft.com/en-us/dotnet/api/system.timers.timer)
- [Event Logging](https://docs.microsoft.com/en-us/dotnet/api/system.diagnostics.eventlog)
- [.NET Framework 4.8.1](https://docs.microsoft.com/en-us/dotnet/framework/whats-new/#net-framework-481)

---

## 📝 Notas Adicionales

- **Compatibilidad**: Windows 7 SP1, Windows 8.1, Windows 10, Windows 11, Windows Server 2012 R2+
- **Permisos**: No requiere permisos elevados para modo simulación
- **Instalación como servicio real**: Requiere permisos de administrador
- **Testing**: Se recomienda usar el modo simulación para desarrollo y pruebas

---

*Desarrollado con ❤️ usando .NET Framework 4.8.1 y Visual Studio 2019*