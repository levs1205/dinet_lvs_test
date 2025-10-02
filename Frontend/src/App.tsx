import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import { ThemeProvider, createTheme } from '@mui/material/styles';
import { CssBaseline, GlobalStyles } from '@mui/material';
import { AuthProvider } from './contexts';
import { ProtectedRoute, Layout } from './components';
import { LoginPage, DashboardPage, OrdersPage, OrderFormPage } from './pages';
import { useAuth } from './hooks';

// Tema personalizado de Material UI
const theme = createTheme({
  palette: {
    mode: 'light',
    primary: {
      main: '#1976d2',
      light: '#42a5f5',
      dark: '#1565c0',
    },
    secondary: {
      main: '#9c27b0',
    },
    background: {
      default: '#f5f5f5',
      paper: '#ffffff',
    },
  },
  typography: {
    h4: {
      fontWeight: 600,
    },
    h6: {
      fontWeight: 600,
    },
  },
  shape: {
    borderRadius: 8,
  },
});

// Componente para manejar las rutas con autenticación
const AppRoutes: React.FC = () => {
  const { isAuthenticated } = useAuth();

  return (
    <Routes>
      {/* Ruta de login - redirige al dashboard si ya está autenticado */}
      <Route 
        path="/login" 
        element={
          isAuthenticated ? <Navigate to="/dashboard" replace /> : <LoginPage />
        } 
      />
      
      {/* Rutas protegidas */}
      <Route 
        path="/dashboard" 
        element={
          <ProtectedRoute>
            <Layout>
              <DashboardPage />
            </Layout>
          </ProtectedRoute>
        } 
      />
      
      <Route 
        path="/orders" 
        element={
          <ProtectedRoute>
            <Layout>
              <OrdersPage />
            </Layout>
          </ProtectedRoute>
        } 
      />
      
      <Route 
        path="/orders/new" 
        element={
          <ProtectedRoute>
            <Layout>
              <OrderFormPage />
            </Layout>
          </ProtectedRoute>
        } 
      />
      
      <Route 
        path="/orders/edit/:id" 
        element={
          <ProtectedRoute>
            <Layout>
              <OrderFormPage />
            </Layout>
          </ProtectedRoute>
        } 
      />
      
      {/* Ruta raíz - redirige según el estado de autenticación */}
      <Route 
        path="/" 
        element={
          <Navigate to={isAuthenticated ? "/dashboard" : "/login"} replace />
        } 
      />
      
      {/* Ruta catch-all para páginas no encontradas */}
      <Route 
        path="*" 
        element={
          <Navigate to={isAuthenticated ? "/dashboard" : "/login"} replace />
        } 
      />
    </Routes>
  );
};

function App() {
  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <GlobalStyles
        styles={{
          body: {
            margin: 0,
            padding: 0,
            fontFamily: theme.typography.fontFamily,
          },
          '#root': {
            minHeight: '100vh',
            display: 'flex',
            flexDirection: 'column',
            width: '100vw',
          },
        }}
      />
      <Router>
        <AuthProvider>
          <AppRoutes />
        </AuthProvider>
      </Router>
    </ThemeProvider>
  );
}

export default App;
