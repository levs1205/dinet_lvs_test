import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import {
  Box,
  Paper,
  Typography,
  TextField,
  Button,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TablePagination,
  IconButton,
  Chip,
  Alert,
  CircularProgress,
  Container,
  useTheme,
  useMediaQuery,
  Toolbar,
  Snackbar,
} from '@mui/material';
import {
  Add as AddIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  Search as SearchIcon,
  Refresh as RefreshIcon,
} from '@mui/icons-material';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import { LocalizationProvider } from '@mui/x-date-pickers/LocalizationProvider';
import { AdapterDayjs } from '@mui/x-date-pickers/AdapterDayjs';
import dayjs, { type Dayjs } from 'dayjs';
import 'dayjs/locale/es';

import { OrderService } from '../services';
import { ConfirmDialog } from '../components';
import type { Order, OrdersResponse, OrdersFilters } from '../types';

// Configurar dayjs en español
dayjs.locale('es');

const OrdersPage: React.FC = () => {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));
  const navigate = useNavigate();
  
  // Estados principales
  const [orders, setOrders] = useState<Order[]>([]);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string>('');
  
  // Estados de paginación
  const [pageNumber, setPageNumber] = useState(0); // Material UI usa 0-based
  const [pageSize, setPageSize] = useState(10);
  const [totalCount, setTotalCount] = useState(0);
  
  // Estados de filtros
  const [customerFilter, setCustomerFilter] = useState('');
  const [startDate, setStartDate] = useState<Dayjs | null>(dayjs());
  const [endDate, setEndDate] = useState<Dayjs | null>(dayjs());
  
  // Estado temporal para el input de customer (para búsqueda en tiempo real)
  const [customerInput, setCustomerInput] = useState('');
  
  // Estados para el diálogo de confirmación de eliminación
  const [deleteDialog, setDeleteDialog] = useState({
    open: false,
    order: null as Order | null,
    loading: false,
  });

  // Estado para mostrar mensajes de éxito
  const [successMessage, setSuccessMessage] = useState<string>('');

  // Función para cargar órdenes
  const loadOrders = async () => {
    try {
      setLoading(true);
      setError('');
      
      const filters: Partial<OrdersFilters> = {
        pageNumber: pageNumber + 1, // API usa 1-based
        pageSize,
        customer: customerFilter,
        startDate: startDate?.format('YYYY-MM-DD') || dayjs().format('YYYY-MM-DD'),
        endDate: endDate?.format('YYYY-MM-DD') || dayjs().format('YYYY-MM-DD'),
      };
      
      const response: OrdersResponse = await OrderService.getOrders(filters);
      
      setOrders(response.items);
      setTotalCount(response.totalCount);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al cargar las órdenes');
    } finally {
      setLoading(false);
    }
  };

  // Cargar órdenes al montar el componente y cuando cambien los filtros
  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        setError('');
        
        const filters: Partial<OrdersFilters> = {
          pageNumber: pageNumber + 1, // API usa 1-based
          pageSize,
          customer: customerFilter,
          startDate: startDate?.format('YYYY-MM-DD') || dayjs().format('YYYY-MM-DD'),
          endDate: endDate?.format('YYYY-MM-DD') || dayjs().format('YYYY-MM-DD'),
        };
        
        const response: OrdersResponse = await OrderService.getOrders(filters);
        
        setOrders(response.items);
        setTotalCount(response.totalCount);
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Error al cargar las órdenes');
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, [pageNumber, pageSize, customerFilter, startDate, endDate]);

  // Funciones de manejo de eventos
  const handlePageChange = (_event: unknown, newPage: number) => {
    setPageNumber(newPage);
  };

  const handlePageSizeChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    setPageSize(parseInt(event.target.value, 10));
    setPageNumber(0); // Reset a la primera página
  };

  const handleCustomerSearch = () => {
    setCustomerFilter(customerInput.trim());
    setPageNumber(0); // Reset a la primera página
  };

  const handleClearFilters = () => {
    setCustomerInput('');
    setCustomerFilter('');
    setStartDate(dayjs());
    setEndDate(dayjs());
    setPageNumber(0);
  };

  const handleRefresh = () => {
    loadOrders();
  };

  const handleNewOrder = () => {
    navigate('/orders/new');
  };

  const handleEditOrder = (order: Order) => {
    navigate(`/orders/edit/${order.id}`);
  };

  const handleDeleteOrder = (order: Order) => {
    setDeleteDialog({
      open: true,
      order: order,
      loading: false,
    });
  };

  const handleConfirmDelete = async () => {
    if (!deleteDialog.order) return;

    setDeleteDialog(prev => ({ ...prev, loading: true }));

    try {
      await OrderService.deleteOrder(deleteDialog.order.id);
      
      // Mostrar mensaje de éxito
      setSuccessMessage(`Orden #${deleteDialog.order.id} eliminada correctamente`);

      // Refrescar la lista de órdenes
      await loadOrders();
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al eliminar la orden');
    } finally {
      // Cerrar el diálogo siempre, independientemente del resultado
      setDeleteDialog({
        open: false,
        order: null,
        loading: false,
      });
    }
  };

  const handleCancelDelete = () => {
    if (deleteDialog.loading) return; // Prevenir cerrar si está procesando

    setDeleteDialog({
      open: false,
      order: null,
      loading: false,
    });
  };

  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('es-PE', {
      style: 'currency',
      currency: 'PEN',
      minimumFractionDigits: 2,
    }).format(amount);
  };

  const formatDateTime = (dateString: string): string => {
    return dayjs(dateString).format('DD/MM/YYYY HH:mm');
  };

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs} adapterLocale="es">
      <Container maxWidth="xl" sx={{ mt: 2, mb: 4, flexGrow: 1 }}>
        <Paper sx={{ p: 3 }}>
          {/* Header */}
          <Box sx={{ mb: 3 }}>
            <Typography variant="h4" component="h1" gutterBottom>
              Gestión de Órdenes de Compra
            </Typography>
            <Typography variant="body2" color="text.secondary">
              Administra y consulta todas las órdenes de compra del sistema
            </Typography>
          </Box>

          {/* Filtros */}
          <Paper variant="outlined" sx={{ p: 2, mb: 3 }}>
            <Typography variant="h6" gutterBottom>
              Filtros de Búsqueda
            </Typography>
            
            <Box sx={{ 
              display: 'grid', 
              gridTemplateColumns: { 
                xs: '1fr', 
                md: '2fr 1fr 1fr 1fr' 
              }, 
              gap: 2,
              alignItems: 'center' 
            }}>
              {/* Filtro de cliente */}
              <Box>
                <TextField
                  fullWidth
                  label="Cliente"
                  value={customerInput}
                  onChange={(e) => setCustomerInput(e.target.value)}
                  onKeyPress={(e) => {
                    if (e.key === 'Enter') {
                      handleCustomerSearch();
                    }
                  }}
                  placeholder="Buscar por nombre de cliente..."
                  size={isMobile ? 'small' : 'medium'}
                />
              </Box>

              {/* Fecha inicio */}
              <Box>
                <DatePicker
                  label="Fecha Inicio"
                  value={startDate}
                  onChange={(newValue) => setStartDate(newValue)}
                  format="DD/MM/YYYY"
                  slotProps={{
                    textField: {
                      fullWidth: true,
                      size: isMobile ? 'small' : 'medium',
                    },
                  }}
                />
              </Box>

              {/* Fecha fin */}
              <Box>
                <DatePicker
                  label="Fecha Fin"
                  value={endDate}
                  onChange={(newValue) => setEndDate(newValue)}
                  format="DD/MM/YYYY"
                  slotProps={{
                    textField: {
                      fullWidth: true,
                      size: isMobile ? 'small' : 'medium',
                    },
                  }}
                />
              </Box>

              {/* Botones de acción */}
              <Box sx={{ display: 'flex', gap: 1, flexDirection: isMobile ? 'column' : 'row' }}>
                <Button
                  variant="contained"
                  startIcon={<SearchIcon />}
                  onClick={handleCustomerSearch}
                  size={isMobile ? 'small' : 'medium'}
                  fullWidth
                >
                  Buscar
                </Button>
                
                <Button
                  variant="outlined"
                  startIcon={<RefreshIcon />}
                  onClick={handleClearFilters}
                  size={isMobile ? 'small' : 'medium'}
                  fullWidth
                >
                  Limpiar
                </Button>
              </Box>
            </Box>

            {/* Filtros activos */}
            {(customerFilter || !startDate?.isSame(dayjs(), 'day') || !endDate?.isSame(dayjs(), 'day')) && (
              <Box sx={{ mt: 2, display: 'flex', gap: 1, flexWrap: 'wrap' }}>
                <Typography variant="body2" color="text.secondary" sx={{ alignSelf: 'center' }}>
                  Filtros activos:
                </Typography>
                {customerFilter && (
                  <Chip
                    label={`Cliente: ${customerFilter}`}
                    onDelete={() => {
                      setCustomerFilter('');
                      setCustomerInput('');
                    }}
                    size="small"
                  />
                )}
                {!startDate?.isSame(dayjs(), 'day') && (
                  <Chip
                    label={`Desde: ${startDate?.format('DD/MM/YYYY')}`}
                    onDelete={() => setStartDate(dayjs())}
                    size="small"
                  />
                )}
                {!endDate?.isSame(dayjs(), 'day') && (
                  <Chip
                    label={`Hasta: ${endDate?.format('DD/MM/YYYY')}`}
                    onDelete={() => setEndDate(dayjs())}
                    size="small"
                  />
                )}
              </Box>
            )}
          </Paper>

          {/* Toolbar con botón Nueva Orden */}
          <Toolbar sx={{ px: { sm: 0 }, mb: 2 }}>
            <Typography variant="h6" component="div" sx={{ flex: '1 1 100%' }}>
              Órdenes ({totalCount})
            </Typography>
            
            <Box sx={{ display: 'flex', gap: 1 }}>
              <IconButton onClick={handleRefresh} disabled={loading}>
                <RefreshIcon />
              </IconButton>
              
              <Button
                variant="contained"
                startIcon={<AddIcon />}
                onClick={handleNewOrder}
                disabled={loading}
              >
                Nueva Orden
              </Button>
            </Box>
          </Toolbar>

          {/* Mensaje de error */}
          {error && (
            <Alert severity="error" sx={{ mb: 2 }}>
              {error}
            </Alert>
          )}

          {/* Tabla de órdenes */}
          <TableContainer>
            <Table>
              <TableHead>
                <TableRow>
                  <TableCell>ID</TableCell>
                  <TableCell>Fecha</TableCell>
                  <TableCell>Cliente</TableCell>
                  <TableCell align="right">Total</TableCell>
                  <TableCell>Creado</TableCell>
                  <TableCell align="center">Acciones</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {loading && (
                  <TableRow>
                    <TableCell colSpan={6} align="center" sx={{ py: 3 }}>
                      <CircularProgress size={40} />
                      <Typography variant="body2" sx={{ mt: 1 }}>
                        Cargando órdenes...
                      </Typography>
                    </TableCell>
                  </TableRow>
                )}
                
                {!loading && orders.length === 0 && (
                  <TableRow>
                    <TableCell colSpan={6} align="center" sx={{ py: 3 }}>
                      <Typography variant="body2" color="text.secondary">
                        No se encontraron órdenes con los filtros aplicados
                      </Typography>
                    </TableCell>
                  </TableRow>
                )}
                
                {!loading && orders.map((order) => (
                  <TableRow key={order.id} hover>
                    <TableCell>
                      <Typography variant="body2" fontWeight="medium">
                        #{order.id}
                      </Typography>
                    </TableCell>
                    <TableCell>
                      {formatDateTime(order.date)}
                    </TableCell>
                    <TableCell>
                      <Typography variant="body2">
                        {order.customer}
                      </Typography>
                    </TableCell>
                    <TableCell align="right">
                      <Typography variant="body2" fontWeight="medium" color="primary">
                        {formatCurrency(order.total)}
                      </Typography>
                    </TableCell>
                    <TableCell>
                      <Typography variant="body2" color="text.secondary">
                        {formatDateTime(order.createdAt)}
                      </Typography>
                    </TableCell>
                    <TableCell align="center">
                      <Box sx={{ display: 'flex', gap: 1, justifyContent: 'center' }}>
                        <IconButton
                          size="small"
                          color="primary"
                          onClick={() => handleEditOrder(order)}
                          title="Editar orden"
                        >
                          <EditIcon fontSize="small" />
                        </IconButton>
                        <IconButton
                          size="small"
                          color="error"
                          onClick={() => handleDeleteOrder(order)}
                          title="Eliminar orden"
                        >
                          <DeleteIcon fontSize="small" />
                        </IconButton>
                      </Box>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </TableContainer>

          {/* Paginación */}
          <TablePagination
            component="div"
            count={totalCount}
            page={pageNumber}
            onPageChange={handlePageChange}
            rowsPerPage={pageSize}
            onRowsPerPageChange={handlePageSizeChange}
            rowsPerPageOptions={[10, 50, 100]}
            labelRowsPerPage="Filas por página:"
            labelDisplayedRows={({ from, to, count }) =>
              `${from}-${to} de ${count !== -1 ? count : `más de ${to}`}`
            }
            sx={{ mt: 2 }}
          />
        </Paper>

        {/* Diálogo de confirmación para eliminar */}
        <ConfirmDialog
          open={deleteDialog.open}
          title="Confirmar Eliminación"
          message={
            deleteDialog.order
              ? `¿Estás seguro de que deseas eliminar la orden #${deleteDialog.order.id} del cliente "${deleteDialog.order.customer}"? Esta acción no se puede deshacer.`
              : ''
          }
          confirmText="Sí, Eliminar"
          cancelText="Cancelar"
          severity="error"
          onConfirm={handleConfirmDelete}
          onCancel={handleCancelDelete}
          loading={deleteDialog.loading}
        />

        {/* Snackbar para mensajes de éxito */}
        <Snackbar
          open={!!successMessage}
          autoHideDuration={4000}
          onClose={() => setSuccessMessage('')}
          anchorOrigin={{ vertical: 'bottom', horizontal: 'center' }}
        >
          <Alert 
            onClose={() => setSuccessMessage('')} 
            severity="success" 
            sx={{ width: '100%' }}
          >
            {successMessage}
          </Alert>
        </Snackbar>
      </Container>
    </LocalizationProvider>
  );
};

export default OrdersPage;