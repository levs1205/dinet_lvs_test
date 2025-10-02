# 📋 Sistema de Gestión de Órdenes de Compra - Frontend

<div align="center">
  <img src="https://img.shields.io/badge/React-18.3.1-61DAFB?style=for-the-badge&logo=react&logoColor=white" alt="React">
  <img src="https://img.shields.io/badge/TypeScript-5.6.2-3178C6?style=for-the-badge&logo=typescript&logoColor=white" alt="TypeScript">
  <img src="https://img.shields.io/badge/Vite-7.1.7-646CFF?style=for-the-badge&logo=vite&logoColor=white" alt="Vite">
  <img src="https://img.shields.io/badge/Material--UI-7.3.3-0081CB?style=for-the-badge&logo=mui&logoColor=white" alt="Material-UI">
</div>

## 📄 Resumen

**Sistema de Gestión de Órdenes de Compra** es una aplicación web moderna desarrollada con React y TypeScript que permite gestionar de forma integral las órdenes de compra de una empresa. La aplicación proporciona una interfaz intuitiva y responsiva para administrar todo el ciclo de vida de las órdenes de compra.

### 🎯 Funcionalidades Principales

#### 🔐 **Gestión de Usuarios**
- **Autenticación segura** con JWT tokens
- **Login responsivo** con validación de formularios
- **Persistencia de sesión** en localStorage
- **Rutas protegidas** con redirección automática
- **Logout seguro** con limpieza de datos

#### 🛒 **Gestión de Órdenes de Compra**
- **Listado paginado** de órdenes con filtros avanzados
- **Creación de órdenes** con cabecera y múltiples detalles
- **Edición completa** de órdenes existentes
- **Eliminación segura** con confirmación
- **Filtros por cliente** y rango de fechas
- **Búsqueda en tiempo real**
- **Cálculo automático** de subtotales y totales
- **Gestión de detalles** con modal intuitivo

#### 💰 **Características Financieras**
- **Formato de moneda** en Soles Peruanos (S/)
- **Cálculos automáticos** de precios y totales
- **Validación de datos** numéricos y de fecha
- **Manejo de timezone** local para fechas

#### 🎨 **Experiencia de Usuario**
- **Diseño responsive** para dispositivos móviles y desktop
- **Material Design** con componentes de Material-UI
- **Feedback visual** con mensajes de éxito y error
- **Indicadores de carga** durante operaciones asíncronas
- **Navegación intuitiva** con breadcrumbs y botones de acción

## 🚀 Ejecución

### 📋 Prerrequisitos

#### Node.js (Recomendado: usar NVM)

**Windows:**
```bash
# Descargar e instalar nvm-windows
# Enlace: https://github.com/coreybutler/nvm-windows/releases
winget install CoreyButler.NVMforWindows
```

**macOS/Linux:**
```bash
# Instalar nvm
curl -o- https://raw.githubusercontent.com/nvm-sh/nvm/v0.39.0/install.sh | bash

# O usando wget
wget -qO- https://raw.githubusercontent.com/nvm-sh/nvm/v0.39.0/install.sh | bash
```

**Enlaces de descarga:**
- 🔗 [NVM para Windows](https://github.com/coreybutler/nvm-windows)
- 🔗 [NVM para macOS/Linux](https://github.com/nvm-sh/nvm)
- 🔗 [Node.js oficial](https://nodejs.org/)

#### Configurar Node.js
```bash
# Instalar y usar Node.js LTS
nvm install --lts
nvm use --lts

# Verificar instalación
node --version  # Debería mostrar v18.x.x o superior
npm --version   # Debería mostrar v9.x.x o superior
```

### ⚙️ Configuración

1. **Clonar el repositorio:**
   ```bash
   git clone <url-del-repositorio>
   cd OrdenesCompra/Frontend
   ```

2. **Instalar dependencias:**
   ```bash
   npm install
   ```

3. **Configurar variables de entorno:**
   ```bash
   # Copiar archivo de ejemplo
   cp .env.example .env
   
   # Editar configuración
   # VITE_API_BASE_URL=https://localhost:7186
   ```

### 🏃‍♂️ Comandos de Ejecución

```bash
# Modo desarrollo (con hot reload)
npm run dev

# Compilar para producción
npm run build

# Previsualizar build de producción
npm run preview

# Verificar código (linting)
npm run lint

# Formatear código
npm run format
```

### 🌐 Acceso a la Aplicación

Una vez ejecutado `npm run dev`, la aplicación estará disponible en:
- 🔗 **Local:** http://localhost:5173
- 📱 **Red:** Use `--host` para exponer en la red local

## 🏗️ Arquitectura

La aplicación sigue una arquitectura modular basada en **separation of concerns** y **clean architecture**, organizando el código en capas bien definidas:

```
src/
├── 📁 assets/          # Recursos estáticos
│   └── react.svg       # Iconos y logos
├── 📁 components/      # Componentes reutilizables
│   ├── ConfirmDialog.tsx    # Diálogos de confirmación
│   ├── Layout.tsx           # Layout principal con navegación
│   ├── OrderDetailModal.tsx # Modal para gestión de detalles
│   ├── ProtectedRoute.tsx   # HOC para rutas protegidas
│   └── index.ts            # Barrel exports
├── 📁 config/          # Configuración centralizada
│   └── index.ts        # Variables de entorno y configuración
├── 📁 contexts/        # React Context para estado global
│   ├── AuthContext.tsx # Context de autenticación
│   └── index.ts        # Barrel exports
├── 📁 hooks/           # Custom hooks reutilizables
│   ├── useAuth.ts      # Hook para gestión de autenticación
│   └── index.ts        # Barrel exports
├── 📁 pages/           # Páginas principales de la aplicación
│   ├── DashboardPage.tsx   # Dashboard principal
│   ├── LoginPage.tsx       # Página de inicio de sesión
│   ├── OrderFormPage.tsx   # Formulario crear/editar órdenes
│   ├── OrdersPage.tsx      # Listado de órdenes
│   └── index.ts           # Barrel exports
├── 📁 services/        # Capa de servicios/API
│   ├── authService.ts     # Servicios de autenticación
│   ├── orderService.ts    # Servicios de órdenes
│   └── index.ts          # Barrel exports
├── 📁 types/           # Definiciones TypeScript
│   ├── auth.ts         # Tipos para autenticación
│   ├── orders.ts       # Tipos para órdenes
│   └── index.ts        # Barrel exports
├── App.tsx             # Componente raíz con routing
├── main.tsx            # Punto de entrada de la aplicación
└── index.css           # Estilos globales
```

### 📂 Descripción Detallada de Carpetas

#### 🧩 **`components/`**
Componentes reutilizables que encapsulan funcionalidad específica:
- **`ConfirmDialog`**: Diálogos de confirmación para acciones destructivas
- **`Layout`**: Estructura base con AppBar y navegación
- **`OrderDetailModal`**: Modal para agregar/editar detalles de órdenes
- **`ProtectedRoute`**: Higher-Order Component para protección de rutas

#### ⚙️ **`config/`**
Configuración centralizada de la aplicación:
- Gestión de variables de entorno
- Configuración de API endpoints
- Validación de configuración requerida

#### 🗃️ **`contexts/`**
Estado global de la aplicación usando React Context:
- **`AuthContext`**: Gestión de estado de autenticación y usuario

#### 🪝 **`hooks/`**
Custom hooks para lógica reutilizable:
- **`useAuth`**: Hook para acceder al contexto de autenticación

#### 📄 **`pages/`**
Componentes de página que representan rutas completas:
- **`LoginPage`**: Interfaz de autenticación
- **`DashboardPage`**: Panel principal (expandible)
- **`OrdersPage`**: Listado con filtros y paginación
- **`OrderFormPage`**: Formulario dual (crear/editar)

#### 🔌 **`services/`**
Capa de abstracción para comunicación con APIs:
- **`authService`**: Autenticación y gestión de tokens
- **`orderService`**: CRUD de órdenes con manejo de errores

#### 📝 **`types/`**
Definiciones TypeScript para type safety:
- Interfaces para requests/responses
- Tipos para estado de la aplicación
- Enums y uniones de tipos

## 🛠️ Stack Tecnológico

### 🎯 **Core Framework**
- **[React 18.3.1](https://reactjs.org/)** - Biblioteca para interfaces de usuario
- **[TypeScript 5.6.2](https://www.typescriptlang.org/)** - Superset tipado de JavaScript
- **[Vite 7.1.7](https://vitejs.dev/)** - Build tool moderno y rápido

### 🎨 **UI/UX**
- **[Material-UI 7.3.3](https://mui.com/)** - Componentes React con Material Design
- **[MUI Icons 7.3.3](https://mui.com/material-ui/material-icons/)** - Iconografía Material Design
- **[Emotion 11.14.0](https://emotion.sh/)** - CSS-in-JS para estilos dinámicos

### 📅 **Gestión de Fechas**
- **[MUI Date Pickers 8.12.0](https://mui.com/x/react-date-pickers/)** - Selectores de fecha avanzados
- **[Day.js 1.11.18](https://day.js.org/)** - Biblioteca ligera para manejo de fechas

### 🌐 **Comunicación HTTP**
- **[Axios 1.12.2](https://axios-http.com/)** - Cliente HTTP con interceptors y manejo de errores

### 🧭 **Navegación**
- **[React Router 6.x](https://reactrouter.com/)** - Enrutamiento declarativo para React

### 🔧 **Herramientas de Desarrollo**
- **[ESLint](https://eslint.org/)** - Linter para JavaScript/TypeScript
- **[Vite PWA Plugin](https://vite-pwa-org.netlify.app/)** - Progressive Web App capabilities

### 📦 **Gestión de Estado**
- **React Context API** - Estado global nativo de React
- **Custom Hooks** - Lógica reutilizable y compartida

### 🔐 **Autenticación**
- **JWT (JSON Web Tokens)** - Autenticación stateless
- **LocalStorage** - Persistencia de sesión

### 🌍 **Internacionalización**
- **Localización ES-PE** - Formato peruano para fechas y monedas
- **Timezone Management** - Manejo correcto de zonas horarias

---

<div align="center">
  <p>🚀 <strong>Desarrollado con ❤️ usando tecnologías modernas</strong></p>
  <p>📧 Para soporte técnico o consultas, contacte a Lincoln Villanueva</p>
</div>
