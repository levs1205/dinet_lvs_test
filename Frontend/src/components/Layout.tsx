import React, { type ReactNode } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import {
  AppBar,
  Toolbar,
  Typography,
  Button,
  Box,
  IconButton,
  Menu,
  MenuItem,
  useTheme,
  useMediaQuery,
} from '@mui/material';
import { 
  LogoutOutlined, 
  AccountCircle, 
  Dashboard as DashboardIcon,
  ShoppingCart as OrdersIcon,
} from '@mui/icons-material';
import { useAuth } from '../hooks';

interface LayoutProps {
  children: ReactNode;
}

const Layout: React.FC<LayoutProps> = ({ children }) => {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));
  const { user, logout } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const [anchorEl, setAnchorEl] = React.useState<null | HTMLElement>(null);

  const handleMenu = (event: React.MouseEvent<HTMLElement>) => {
    setAnchorEl(event.currentTarget);
  };

  const handleClose = () => {
    setAnchorEl(null);
  };

  const handleLogout = () => {
    handleClose();
    logout();
  };

  const handleNavigation = (path: string) => {
    navigate(path);
  };

  const isCurrentPage = (path: string) => {
    return location.pathname === path;
  };

  return (
    <Box sx={{ flexGrow: 1, minHeight: '100vh', display: 'flex', flexDirection: 'column' }}>
      {/* App Bar */}
      <AppBar position="static">
        <Toolbar>
          <DashboardIcon sx={{ mr: 2 }} />
          <Typography variant="h6" component="div" sx={{ flexGrow: 1 }}>
            Sistema de Órdenes de Compra
          </Typography>
          
          {/* Navegación */}
          {!isMobile && (
            <Box sx={{ display: 'flex', gap: 1, mr: 2 }}>
              <Button
                color="inherit"
                startIcon={<DashboardIcon />}
                onClick={() => handleNavigation('/dashboard')}
                variant={isCurrentPage('/dashboard') ? 'outlined' : 'text'}
                sx={{
                  borderColor: isCurrentPage('/dashboard') ? 'white' : 'transparent',
                  '&:hover': {
                    backgroundColor: 'rgba(255, 255, 255, 0.1)',
                  },
                }}
              >
                Dashboard
              </Button>
              <Button
                color="inherit"
                startIcon={<OrdersIcon />}
                onClick={() => handleNavigation('/orders')}
                variant={isCurrentPage('/orders') ? 'outlined' : 'text'}
                sx={{
                  borderColor: isCurrentPage('/orders') ? 'white' : 'transparent',
                  '&:hover': {
                    backgroundColor: 'rgba(255, 255, 255, 0.1)',
                  },
                }}
              >
                Órdenes
              </Button>
            </Box>
          )}
          
          {/* Usuario y menú */}
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            {!isMobile && (
              <Typography variant="body2" sx={{ mr: 1 }}>
                {user?.username} ({user?.role})
              </Typography>
            )}
            
            <IconButton
              size="large"
              aria-label="account of current user"
              aria-controls="menu-appbar"
              aria-haspopup="true"
              onClick={handleMenu}
              color="inherit"
            >
              <AccountCircle />
            </IconButton>
            
            <Menu
              id="menu-appbar"
              anchorEl={anchorEl}
              anchorOrigin={{
                vertical: 'top',
                horizontal: 'right',
              }}
              keepMounted
              transformOrigin={{
                vertical: 'top',
                horizontal: 'right',
              }}
              open={Boolean(anchorEl)}
              onClose={handleClose}
            >
              {isMobile && (
                <>
                  <MenuItem disabled>
                    <Typography variant="body2">
                      {user?.username} ({user?.role})
                    </Typography>
                  </MenuItem>
                  <MenuItem onClick={() => { handleClose(); handleNavigation('/dashboard'); }}>
                    <DashboardIcon sx={{ mr: 1 }} />
                    Dashboard
                  </MenuItem>
                  <MenuItem onClick={() => { handleClose(); handleNavigation('/orders'); }}>
                    <OrdersIcon sx={{ mr: 1 }} />
                    Órdenes
                  </MenuItem>
                </>
              )}
              <MenuItem onClick={handleLogout}>
                <LogoutOutlined sx={{ mr: 1 }} />
                Cerrar Sesión
              </MenuItem>
            </Menu>
            
            {!isMobile && (
              <Button
                color="inherit"
                startIcon={<LogoutOutlined />}
                onClick={logout}
                sx={{ ml: 1 }}
              >
                Cerrar Sesión
              </Button>
            )}
          </Box>
        </Toolbar>
      </AppBar>

      {/* Contenido principal */}
      <Box sx={{ flexGrow: 1, display: 'flex', flexDirection: 'column' }}>
        {children}
      </Box>
    </Box>
  );
};

export default Layout;