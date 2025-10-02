import React, { useState, useEffect } from 'react';
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Button,
  TextField,
  Box,
  Typography,
  useTheme,
  useMediaQuery,
} from '@mui/material';
import { Add as AddIcon, Save as SaveIcon } from '@mui/icons-material';
import type { OrderDetail } from '../types';

interface OrderDetailModalProps {
  open: boolean;
  detail?: OrderDetail | null; // null para nuevo, OrderDetail para editar
  onSave: (detail: Omit<OrderDetail, 'id' | 'subtotal'>) => void;
  onCancel: () => void;
}

const OrderDetailModal: React.FC<OrderDetailModalProps> = ({
  open,
  detail,
  onSave,
  onCancel,
}) => {
  const theme = useTheme();
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'));
  const isEditing = !!detail;

  // Estados del formulario
  const [formData, setFormData] = useState({
    product: '',
    quantity: 1,
    unitPrice: 0,
  });
  
  // Estados de validación
  const [errors, setErrors] = useState({
    product: '',
    quantity: '',
    unitPrice: '',
  });

  // Reiniciar formulario cuando se abre/cierra el modal
  useEffect(() => {
    if (open) {
      if (detail) {
        // Editar: cargar datos existentes
        setFormData({
          product: detail.product,
          quantity: detail.quantity,
          unitPrice: detail.unitPrice,
        });
      } else {
        // Nuevo: resetear formulario
        setFormData({
          product: '',
          quantity: 1,
          unitPrice: 0,
        });
      }
      setErrors({ product: '', quantity: '', unitPrice: '' });
    }
  }, [open, detail]);

  const handleInputChange = (field: keyof typeof formData) => (
    event: React.ChangeEvent<HTMLInputElement>
  ) => {
    const value = event.target.value;
    
    if (field === 'quantity') {
      // Solo números enteros
      const intValue = parseInt(value) || 0;
      setFormData(prev => ({ ...prev, [field]: intValue }));
    } else if (field === 'unitPrice') {
      // Números con hasta 2 decimales
      const floatValue = parseFloat(value) || 0;
      setFormData(prev => ({ ...prev, [field]: floatValue }));
    } else {
      setFormData(prev => ({ ...prev, [field]: value }));
    }
    
    // Limpiar error del campo
    if (errors[field]) {
      setErrors(prev => ({ ...prev, [field]: '' }));
    }
  };

  const validateForm = (): boolean => {
    const newErrors = { product: '', quantity: '', unitPrice: '' };
    let isValid = true;

    // Validar producto
    if (!formData.product.trim()) {
      newErrors.product = 'El producto es requerido';
      isValid = false;
    }

    // Validar cantidad
    if (formData.quantity <= 0) {
      newErrors.quantity = 'La cantidad debe ser mayor a 0';
      isValid = false;
    }

    // Validar precio unitario
    if (formData.unitPrice <= 0) {
      newErrors.unitPrice = 'El precio unitario debe ser mayor a 0';
      isValid = false;
    }

    setErrors(newErrors);
    return isValid;
  };

  const handleSave = () => {
    if (validateForm()) {
      onSave({
        product: formData.product.trim(),
        quantity: formData.quantity,
        unitPrice: Number(formData.unitPrice.toFixed(2)), // Redondear a 2 decimales
      });
    }
  };

  const handleKeyPress = (event: React.KeyboardEvent) => {
    if (event.key === 'Enter') {
      handleSave();
    }
  };

  const calculateSubtotal = (): number => {
    return formData.quantity * formData.unitPrice;
  };

  return (
    <Dialog
      open={open}
      onClose={onCancel}
      maxWidth="sm"
      fullWidth
      fullScreen={isMobile}
    >
      <DialogTitle>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
          {isEditing ? <SaveIcon color="primary" /> : <AddIcon color="primary" />}
          <Typography variant="h6">
            {isEditing ? 'Editar Detalle' : 'Agregar Detalle'}
          </Typography>
        </Box>
      </DialogTitle>

      <DialogContent>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 3, pt: 2 }}>
          {/* Producto */}
          <TextField
            label="Producto"
            value={formData.product}
            onChange={handleInputChange('product')}
            onKeyPress={handleKeyPress}
            error={!!errors.product}
            helperText={errors.product}
            fullWidth
            autoFocus
            placeholder="Nombre del producto"
          />

          {/* Cantidad */}
          <TextField
            label="Cantidad"
            type="number"
            value={formData.quantity}
            onChange={handleInputChange('quantity')}
            onKeyPress={handleKeyPress}
            error={!!errors.quantity}
            helperText={errors.quantity}
            fullWidth
            inputProps={{ min: 1, step: 1 }}
            placeholder="Cantidad"
          />

          {/* Precio Unitario */}
          <TextField
            label="Precio Unitario"
            type="number"
            value={formData.unitPrice}
            onChange={handleInputChange('unitPrice')}
            onKeyPress={handleKeyPress}
            error={!!errors.unitPrice}
            helperText={errors.unitPrice}
            fullWidth
            inputProps={{ min: 0.01, step: 0.01 }}
            placeholder="0.00"
          />

          {/* Subtotal (solo lectura) */}
          <Box sx={{ 
            p: 2, 
            bgcolor: theme.palette.grey[50], 
            borderRadius: 1,
            border: `1px solid ${theme.palette.grey[300]}` 
          }}>
            <Typography variant="body2" color="text.secondary" gutterBottom>
              Subtotal
            </Typography>
            <Typography variant="h6" color="primary">
              €{calculateSubtotal().toFixed(2)}
            </Typography>
          </Box>
        </Box>
      </DialogContent>

      <DialogActions sx={{ px: 3, pb: 2 }}>
        <Button
          onClick={onCancel}
          variant="outlined"
          color="inherit"
        >
          Cancelar
        </Button>
        <Button
          onClick={handleSave}
          variant="contained"
          startIcon={isEditing ? <SaveIcon /> : <AddIcon />}
        >
          {isEditing ? 'Guardar' : 'Agregar'}
        </Button>
      </DialogActions>
    </Dialog>
  );
};

export default OrderDetailModal;