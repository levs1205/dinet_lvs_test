import React, { useState, useEffect } from 'react';
import { useNavigate, useParams } from 'react-router-dom';
import {
  Container,
  Paper,
  Typography,
  TextField,
  Button,
  Box,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  IconButton,
  Alert,
  Divider,
  useTheme,
  useMediaQuery,
  Snackbar,
} from '@mui/material';
import {
  Save as SaveIcon,
  Add as AddIcon,
  Edit as EditIcon,
  Delete as DeleteIcon,
  ArrowBack as ArrowBackIcon,
} from '@mui/icons-material';
import { DatePicker } from '@mui/x-date-pickers/DatePicker';
import { LocalizationProvider } from '@mui/x-date-pickers/LocalizationProvider';
import { AdapterDayjs } from '@mui/x-date-pickers/AdapterDayjs';
import dayjs, { type Dayjs } from 'dayjs';
import 'dayjs/locale/es';

import { OrderService, formatDateTimeForApi } from '../services';
import { ConfirmDialog, OrderDetailModal } from '../components';
import type { OrderDetail, CreateOrderRequest, UpdateOrderRequest } from '../types';

// Configurar dayjs en español
dayjs.locale('es');

const OrderFormPage: React.FC = () => {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('md'));
  const navigate = useNavigate();
  const { id } = useParams<{ id: string }>();
  
  // Determinar si estamos editando o creando
  const isEditMode = Boolean(id);
  const orderId = id ? parseInt(id, 10) : null;

  // Estados del formulario de cabecera
  const [customer, setCustomer] = useState('');
  const [date, setDate] = useState<Dayjs | null>(dayjs());
  
  // Estados de los detalles
  const [details, setDetails] = useState<OrderDetail[]>([]);
  const [nextDetailId, setNextDetailId] = useState(1); // Para IDs temporales
  
  // Estados de modales y diálogos
  const [detailModal, setDetailModal] = useState({
    open: false,
    detail: null as OrderDetail | null,
    editIndex: -1,
  });
  
  const [deleteDialog, setDeleteDialog] = useState({
    open: false,
    index: -1,
  });
  
  // Estados de feedback
  const [loading, setLoading] = useState(false);
  const [loadingOrder, setLoadingOrder] = useState(false); // Para cargar orden en modo edición
  const [error, setError] = useState('');
  const [successMessage, setSuccessMessage] = useState('');

  // Cargar orden para edición
  useEffect(() => {
    const loadOrder = async () => {
      if (isEditMode && orderId) {
        setLoadingOrder(true);
        try {
          const orderData = await OrderService.getOrderById(orderId);
          
          // Cargar datos de cabecera
          setCustomer(orderData.customer);
          setDate(dayjs(orderData.date));
          
          // Cargar detalles
          setDetails(orderData.details);
          
          // Actualizar el próximo ID para nuevos detalles
          const maxId = orderData.details.reduce((max, detail) => 
            Math.max(max, detail.id || 0), 0
          );
          setNextDetailId(maxId + 1);
          
        } catch (err) {
          const message = err instanceof Error ? err.message : 'Error al cargar la orden';
          setError(message);
        } finally {
          setLoadingOrder(false);
        }
      }
    };
    
    loadOrder();
  }, [isEditMode, orderId]);

  // Calcular el total de la orden
  const calculateTotal = (): number => {
    return details.reduce((total, detail) => {
      const subtotal = detail.quantity * detail.unitPrice;
      return total + subtotal;
    }, 0);
  };

  // Manejar cambios en customer
  const handleCustomerChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    setCustomer(event.target.value);
    if (error) setError(''); // Limpiar errores
  };

  // Manejar cambios en fecha
  const handleDateChange = (newValue: Dayjs | null) => {
    setDate(newValue);
    if (error) setError(''); // Limpiar errores
  };

  // Abrir modal para agregar detalle
  const handleAddDetail = () => {
    setDetailModal({
      open: true,
      detail: null,
      editIndex: -1,
    });
  };

  // Abrir modal para editar detalle
  const handleEditDetail = (index: number) => {
    setDetailModal({
      open: true,
      detail: details[index],
      editIndex: index,
    });
  };

  // Guardar detalle (agregar o editar)
  const handleSaveDetail = (detailData: Omit<OrderDetail, 'id' | 'subtotal'>) => {
    if (detailModal.editIndex >= 0) {
      // Editar detalle existente - mantener el ID original
      const existingDetail = details[detailModal.editIndex];
      const updatedDetail: OrderDetail = {
        ...detailData,
        id: existingDetail.id, // Mantener ID original
      };
      
      const updatedDetails = [...details];
      updatedDetails[detailModal.editIndex] = updatedDetail;
      setDetails(updatedDetails);
    } else {
      // Agregar nuevo detalle
      const newDetail: OrderDetail = {
        ...detailData,
        id: isEditMode ? 0 : nextDetailId, // 0 para nuevos en modo edición, ID temporal para modo creación
      };
      
      setDetails(prev => [...prev, newDetail]);
      
      // Solo incrementar el ID temporal en modo creación
      if (!isEditMode) {
        setNextDetailId(prev => prev + 1);
      }
    }

    // Cerrar modal
    setDetailModal({
      open: false,
      detail: null,
      editIndex: -1,
    });
  };

  // Cancelar modal de detalle
  const handleCancelDetail = () => {
    setDetailModal({
      open: false,
      detail: null,
      editIndex: -1,
    });
  };

  // Abrir diálogo de confirmación para eliminar
  const handleDeleteDetail = (index: number) => {
    setDeleteDialog({
      open: true,
      index,
    });
  };

  // Confirmar eliminación de detalle
  const handleConfirmDeleteDetail = () => {
    const updatedDetails = details.filter((_, index) => index !== deleteDialog.index);
    setDetails(updatedDetails);
    setDeleteDialog({ open: false, index: -1 });
  };

  // Cancelar eliminación
  const handleCancelDeleteDetail = () => {
    setDeleteDialog({ open: false, index: -1 });
  };

  // Validar formulario
  const validateForm = (): boolean => {
    if (!customer.trim()) {
      setError('El cliente es requerido');
      return false;
    }

    if (!date) {
      setError('La fecha es requerida');
      return false;
    }

    if (details.length === 0) {
      setError('Debe agregar al menos un detalle a la orden');
      return false;
    }

    return true;
  };

  // Guardar orden
  const handleSaveOrder = async () => {
    if (!validateForm()) return;

    setLoading(true);
    setError('');

    try {
      if (isEditMode && orderId) {
        // Modo edición
        const orderData: UpdateOrderRequest = {
          customer: customer.trim(),
          date: formatDateTimeForApi(date!.toDate()),
          details: details.map(detail => ({
            id: detail.id || 0, // 0 para nuevos detalles
            product: detail.product,
            quantity: detail.quantity,
            unitPrice: detail.unitPrice,
          })),
        };

        await OrderService.updateOrder(orderId, orderData);
        setSuccessMessage('Orden actualizada correctamente');
      } else {
        // Modo creación
        const orderData: CreateOrderRequest = {
          customer: customer.trim(),
          date: formatDateTimeForApi(date!.toDate()),
          details: details.map(detail => ({
            product: detail.product,
            quantity: detail.quantity,
            unitPrice: detail.unitPrice,
          })),
        };

        await OrderService.createOrder(orderData);
        setSuccessMessage('Orden creada correctamente');
      }
      
      // Redirigir a la lista de órdenes después de un breve delay
      setTimeout(() => {
        navigate('/orders');
      }, 2000);
      
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Error al guardar la orden');
    } finally {
      setLoading(false);
    }
  };

  // Volver a la lista
  const handleGoBack = () => {
    navigate('/orders');
  };

  const formatCurrency = (amount: number): string => {
    return new Intl.NumberFormat('es-PE', {
      style: 'currency',
      currency: 'PEN',
      minimumFractionDigits: 2,
    }).format(amount);
  };

  return (
    <LocalizationProvider dateAdapter={AdapterDayjs} adapterLocale="es">
      <Container maxWidth="lg" sx={{ mt: 2, mb: 4, flexGrow: 1 }}>
        <Paper sx={{ p: 3 }}>
          {/* Mostrar loading inicial */}
          {loadingOrder ? (
            <Box sx={{ display: 'flex', justifyContent: 'center', p: 4 }}>
              <Typography>Cargando orden...</Typography>
            </Box>
          ) : (
            <>
              {/* Header */}
              <Box sx={{ mb: 3, display: 'flex', alignItems: 'center', gap: 2 }}>
                <IconButton onClick={handleGoBack} color="primary">
                  <ArrowBackIcon />
                </IconButton>
                <Box>
                  <Typography variant="h4" component="h1">
                    {isEditMode ? 'Editar Orden de Compra' : 'Nueva Orden de Compra'}
                  </Typography>
                  <Typography variant="body2" color="text.secondary">
                    {isEditMode 
                      ? 'Modifique la información de la orden y los detalles' 
                      : 'Complete la información de la cabecera y agregue los detalles'
                    }
                  </Typography>
                </Box>
              </Box>

              {/* Mensaje de error */}
              {error && (
                <Alert severity="error" sx={{ mb: 3 }}>
                  {error}
                </Alert>
              )}

          {/* Formulario de Cabecera */}
          <Paper variant="outlined" sx={{ p: 3, mb: 3 }}>
            <Typography variant="h6" gutterBottom>
              Información de la Orden
            </Typography>

            <Box sx={{ 
              display: 'grid', 
              gridTemplateColumns: isMobile ? '1fr' : '2fr 1fr 1fr',
              gap: 3,
              alignItems: 'start',
              mt: 2
            }}>
              {/* Cliente */}
              <TextField
                label="Cliente"
                value={customer}
                onChange={handleCustomerChange}
                fullWidth
                required
                placeholder="Nombre del cliente"
                disabled={loading}
              />

              {/* Fecha */}
              <DatePicker
                label="Fecha de la Orden"
                value={date}
                onChange={handleDateChange}
                format="DD/MM/YYYY"
                disabled={loading}
                slotProps={{
                  textField: {
                    fullWidth: true,
                    required: true,
                  },
                }}
              />

              {/* Total */}
              <Box sx={{ 
                p: 2, 
                bgcolor: theme.palette.primary.light,
                borderRadius: 1,
                textAlign: 'center'
              }}>
                <Typography variant="body2" color="primary.contrastText" gutterBottom>
                  Total de la Orden
                </Typography>
                <Typography variant="h5" color="primary.contrastText" fontWeight="bold">
                  {formatCurrency(calculateTotal())}
                </Typography>
              </Box>
            </Box>
          </Paper>

          {/* Botones de Acción */}
          <Box sx={{ mb: 3, display: 'flex', gap: 2, flexWrap: 'wrap' }}>
            <Button
              variant="contained"
              startIcon={<SaveIcon />}
              onClick={handleSaveOrder}
              disabled={loading || details.length === 0}
              size={isMobile ? 'small' : 'medium'}
            >
              {loading 
                ? 'Guardando...' 
                : isEditMode 
                  ? 'Actualizar Orden' 
                  : 'Guardar Orden'
              }
            </Button>
            
            <Button
              variant="outlined"
              startIcon={<AddIcon />}
              onClick={handleAddDetail}
              disabled={loading}
              size={isMobile ? 'small' : 'medium'}
            >
              Agregar Detalle
            </Button>
          </Box>

          <Divider sx={{ mb: 3 }} />

          {/* Lista de Detalles */}
          <Box>
            <Typography variant="h6" gutterBottom>
              Detalles de la Orden ({details.length})
            </Typography>

            {details.length === 0 ? (
              <Paper variant="outlined" sx={{ p: 4, textAlign: 'center' }}>
                <Typography variant="body2" color="text.secondary">
                  No hay detalles agregados. Use el botón "Agregar Detalle" para empezar.
                </Typography>
              </Paper>
            ) : (
              <TableContainer component={Paper} variant="outlined">
                <Table>
                  <TableHead>
                    <TableRow>
                      <TableCell>Producto</TableCell>
                      <TableCell align="center">Cantidad</TableCell>
                      <TableCell align="right">Precio Unit.</TableCell>
                      <TableCell align="right">Subtotal</TableCell>
                      <TableCell align="center">Acciones</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {details.map((detail, index) => {
                      const subtotal = detail.quantity * detail.unitPrice;
                      return (
                        <TableRow key={detail.id} hover>
                          <TableCell>
                            <Typography variant="body2">
                              {detail.product}
                            </Typography>
                          </TableCell>
                          <TableCell align="center">
                            {detail.quantity}
                          </TableCell>
                          <TableCell align="right">
                            {formatCurrency(detail.unitPrice)}
                          </TableCell>
                          <TableCell align="right">
                            <Typography variant="body2" fontWeight="medium" color="primary">
                              {formatCurrency(subtotal)}
                            </Typography>
                          </TableCell>
                          <TableCell align="center">
                            <Box sx={{ display: 'flex', gap: 1, justifyContent: 'center' }}>
                              <IconButton
                                size="small"
                                color="primary"
                                onClick={() => handleEditDetail(index)}
                                disabled={loading}
                                title="Editar detalle"
                              >
                                <EditIcon fontSize="small" />
                              </IconButton>
                              <IconButton
                                size="small"
                                color="error"
                                onClick={() => handleDeleteDetail(index)}
                                disabled={loading}
                                title="Eliminar detalle"
                              >
                                <DeleteIcon fontSize="small" />
                              </IconButton>
                            </Box>
                          </TableCell>
                        </TableRow>
                      );
                    })}
                  </TableBody>
                </Table>
              </TableContainer>
            )}
          </Box>
            </>
          )}
        </Paper>

        {/* Modal de Detalle */}
        <OrderDetailModal
          open={detailModal.open}
          detail={detailModal.detail}
          onSave={handleSaveDetail}
          onCancel={handleCancelDetail}
        />

        {/* Diálogo de Confirmación para Eliminar Detalle */}
        <ConfirmDialog
          open={deleteDialog.open}
          title="Confirmar Eliminación"
          message="¿Estás seguro de que deseas eliminar este detalle? Esta acción no se puede deshacer."
          confirmText="Sí, Eliminar"
          cancelText="Cancelar"
          severity="warning"
          onConfirm={handleConfirmDeleteDetail}
          onCancel={handleCancelDeleteDetail}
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

export default OrderFormPage;