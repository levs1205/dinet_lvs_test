// Configuración de variables de entorno
// Este archivo centraliza la configuración de la aplicación

interface AppConfig {
  apiBaseUrl: string;
  appName: string;
  appVersion: string;
}

// Función para validar que las variables requeridas estén presentes
const validateEnvironment = (): void => {
  const requiredVars = ['VITE_API_BASE_URL'];
  const missingVars = requiredVars.filter(varName => !import.meta.env[varName]);
  
  if (missingVars.length > 0) {
    console.warn(
      `Variables de entorno faltantes: ${missingVars.join(', ')}. ` +
      'Usando valores por defecto.'
    );
  }
};

// Validar al cargar
validateEnvironment();

// Configuración de la aplicación
export const config: AppConfig = {
  apiBaseUrl: import.meta.env.VITE_API_BASE_URL || 'https://localhost:7186',
  appName: import.meta.env.VITE_APP_NAME || 'Sistema de Órdenes de Compra',
  appVersion: import.meta.env.VITE_APP_VERSION || '1.0.0',
};

// Para debugging en desarrollo
if (import.meta.env.DEV) {
  console.log('🔧 Configuración de la aplicación:', config);
}

export default config;