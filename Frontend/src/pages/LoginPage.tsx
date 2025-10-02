import React, { useState } from 'react';
import {
  Box,
  Paper,
  TextField,
  Button,
  Typography,
  Alert,
  CircularProgress,
  Container,
  useTheme,
  useMediaQuery,
} from '@mui/material';
import { LockOutlined } from '@mui/icons-material';
import { useAuth } from '../hooks';
import type { LoginRequest } from '../types';

const LoginPage: React.FC = () => {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));
  const { login, isLoading } = useAuth();
  
  const [credentials, setCredentials] = useState<LoginRequest>({
    username: '',
    password: '',
  });
  const [error, setError] = useState<string>('');

  const handleChange = (field: keyof LoginRequest) => (
    event: React.ChangeEvent<HTMLInputElement>
  ) => {
    setCredentials(prev => ({
      ...prev,
      [field]: event.target.value,
    }));
    // Limpiar error cuando el usuario empiece a escribir
    if (error) {
      setError('');
    }
  };

  const handleSubmit = async (event: React.FormEvent) => {
    event.preventDefault();
    
    // Validaciones básicas
    if (!credentials.username.trim()) {
      setError('El nombre de usuario es requerido');
      return;
    }
    if (!credentials.password.trim()) {
      setError('La contraseña es requerida');
      return;
    }

    try {
      await login(credentials);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al iniciar sesión');
    }
  };

  return (
    <Container
      component="main"
      maxWidth="sm"
      sx={{
        height: '100vh',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        padding: theme.spacing(2),
      }}
    >
      <Paper
        elevation={isMobile ? 0 : 6}
        sx={{
          padding: theme.spacing(4),
          width: '100%',
          maxWidth: 400,
          borderRadius: isMobile ? 0 : 2,
        }}
      >
        <Box
          sx={{
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
          }}
        >
          {/* Logo/Icono */}
          <Box
            sx={{
              backgroundColor: theme.palette.primary.main,
              borderRadius: '50%',
              padding: theme.spacing(1),
              marginBottom: theme.spacing(2),
            }}
          >
            <LockOutlined sx={{ color: 'white', fontSize: 24 }} />
          </Box>

          {/* Título */}
          <Typography
            component="h1"
            variant={isMobile ? 'h5' : 'h4'}
            sx={{
              marginBottom: theme.spacing(3),
              color: theme.palette.text.primary,
              fontWeight: 500,
            }}
          >
            Iniciar Sesión
          </Typography>

          {/* Mensaje de error */}
          {error && (
            <Alert
              severity="error"
              sx={{
                width: '100%',
                marginBottom: theme.spacing(2),
              }}
            >
              {error}
            </Alert>
          )}

          {/* Formulario */}
          <Box
            component="form"
            onSubmit={handleSubmit}
            sx={{
              width: '100%',
              display: 'flex',
              flexDirection: 'column',
              gap: theme.spacing(2),
            }}
          >
            <TextField
              required
              fullWidth
              id="username"
              label="Usuario"
              name="username"
              autoComplete="username"
              autoFocus
              value={credentials.username}
              onChange={handleChange('username')}
              disabled={isLoading}
              variant="outlined"
              size={isMobile ? 'small' : 'medium'}
            />

            <TextField
              required
              fullWidth
              name="password"
              label="Contraseña"
              type="password"
              id="password"
              autoComplete="current-password"
              value={credentials.password}
              onChange={handleChange('password')}
              disabled={isLoading}
              variant="outlined"
              size={isMobile ? 'small' : 'medium'}
            />

            <Button
              type="submit"
              fullWidth
              variant="contained"
              disabled={isLoading}
              sx={{
                marginTop: theme.spacing(1),
                paddingY: theme.spacing(1.5),
                fontSize: isMobile ? '0.875rem' : '1rem',
                position: 'relative',
              }}
            >
              {isLoading ? (
                <>
                  <CircularProgress
                    size={20}
                    sx={{
                      position: 'absolute',
                      left: '50%',
                      marginLeft: '-10px',
                    }}
                  />
                  <span style={{ opacity: 0 }}>Iniciando sesión...</span>
                </>
              ) : (
                'Iniciar Sesión'
              )}
            </Button>
          </Box>
        </Box>
      </Paper>
    </Container>
  );
};

export default LoginPage;