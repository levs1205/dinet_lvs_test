import React from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Typography,
  Container,
  Paper,
  Box,
  Avatar,
  useTheme,
  useMediaQuery,
} from '@mui/material';
import { Dashboard as DashboardIcon } from '@mui/icons-material';
import { useAuth } from '../hooks';

const DashboardPage: React.FC = () => {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));
  const { user } = useAuth();
  const navigate = useNavigate();

  return (
    <Container maxWidth="lg" sx={{ mt: 4, mb: 4, flexGrow: 1 }}>
        <Paper
          sx={{
            p: 3,
            display: 'flex',
            flexDirection: 'column',
            alignItems: 'center',
            minHeight: '400px',
            justifyContent: 'center',
          }}
        >
          <Avatar
            sx={{
              bgcolor: theme.palette.primary.main,
              width: 80,
              height: 80,
              mb: 2,
            }}
          >
            <DashboardIcon sx={{ fontSize: 40 }} />
          </Avatar>
          
          <Typography variant="h4" component="h1" gutterBottom align="center">
            ¡Bienvenido al Dashboard!
          </Typography>
          
          <Typography variant="h6" color="text.secondary" align="center" sx={{ mb: 2 }}>
            Usuario: {user?.username}
          </Typography>
          
          <Typography variant="body1" color="text.secondary" align="center" sx={{ mb: 3 }}>
            Rol: {user?.role}
          </Typography>
          
          <Box
            sx={{
              display: 'flex',
              flexDirection: isMobile ? 'column' : 'row',
              gap: 2,
              mt: 3,
              width: '100%',
              maxWidth: '600px',
            }}
          >
            <Paper
              sx={{
                p: 2,
                flex: 1,
                textAlign: 'center',
                border: `1px solid ${theme.palette.divider}`,
                cursor: 'pointer',
                '&:hover': {
                  bgcolor: theme.palette.action.hover,
                },
              }}
              onClick={() => navigate('/orders')}
            >
              <Typography variant="h6" color="primary" gutterBottom>
                Módulo de Órdenes
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Gestión de órdenes de compra
              </Typography>
            </Paper>
            
            <Paper
              sx={{
                p: 2,
                flex: 1,
                textAlign: 'center',
                border: `1px solid ${theme.palette.divider}`,
              }}
            >
              <Typography variant="h6" color="primary" gutterBottom>
                Reportes
              </Typography>
              <Typography variant="body2" color="text.secondary">
                Análisis y estadísticas
              </Typography>
            </Paper>
          </Box>
          
          <Typography variant="body2" color="text.secondary" align="center" sx={{ mt: 3 }}>
            Sistema funcionando correctamente. Tu sesión expira el:{' '}
            {user?.expiresAt ? new Date(user.expiresAt).toLocaleString('es-ES') : 'N/A'}
          </Typography>
        </Paper>
      </Container>
  );
};

export default DashboardPage;