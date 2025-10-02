import axios, { type AxiosResponse } from 'axios';
import type { 
  OrdersResponse, 
  OrdersFilters, 
  CreateOrderRequest, 
  CreateOrderResponse,
  OrderWithDetails,
  UpdateOrderRequest,
  UpdateOrderResponse
} from '../types';
import { config } from '../config';

const API_BASE_URL = config.apiBaseUrl;

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

// Función para obtener el token del localStorage y configurar el header
const getAuthToken = (): string | null => {
  const userStr = localStorage.getItem('user');
  if (userStr) {
    const user = JSON.parse(userStr);
    return user.token;
  }
  return null;
};

// Interceptor para agregar el token a todas las requests
api.interceptors.request.use((config) => {
  const token = getAuthToken();
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// Función para formatear fecha en formato YYYY-MM-DD (zona horaria local)
const formatDateForApi = (date: Date): string => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
};

// Función para formatear fecha y hora en formato ISO pero manteniendo zona horaria local
export const formatDateTimeForApi = (date: Date): string => {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  const hours = String(date.getHours()).padStart(2, '0');
  const minutes = String(date.getMinutes()).padStart(2, '0');
  const seconds = String(date.getSeconds()).padStart(2, '0');
  
  // Obtener offset de zona horaria
  const timezoneOffset = -date.getTimezoneOffset();
  const offsetHours = Math.floor(Math.abs(timezoneOffset) / 60);
  const offsetMinutes = Math.abs(timezoneOffset) % 60;
  const offsetSign = timezoneOffset >= 0 ? '+' : '-';
  const formattedOffset = `${offsetSign}${String(offsetHours).padStart(2, '0')}:${String(offsetMinutes).padStart(2, '0')}`;
  
  return `${year}-${month}-${day}T${hours}:${minutes}:${seconds}${formattedOffset}`;
};

// Función para obtener la fecha actual en formato YYYY-MM-DD
const getTodayDate = (): string => {
  return formatDateForApi(new Date());
};

export class OrderService {
  static async getOrders(filters?: Partial<OrdersFilters>): Promise<OrdersResponse> {
    try {
      const defaultFilters: OrdersFilters = {
        pageNumber: 1,
        pageSize: 10,
        customer: '',
        startDate: getTodayDate(),
        endDate: getTodayDate(),
      };

      const finalFilters = { ...defaultFilters, ...filters };

      const params = new URLSearchParams();
      params.append('pageNumber', finalFilters.pageNumber.toString());
      params.append('pageSize', finalFilters.pageSize.toString());
      
      if (finalFilters.customer.trim()) {
        params.append('customer', finalFilters.customer);
      }
      
      params.append('startDate', finalFilters.startDate);
      params.append('endDate', finalFilters.endDate);

      const response: AxiosResponse<OrdersResponse> = await api.get(
        `/api/Orders?${params.toString()}`
      );
      
      return response.data;
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        if (error.response) {
          // El servidor respondió con un status diferente a 2xx
          const errorMessage = error.response.data?.message || 'Error al cargar las órdenes';
          throw new Error(errorMessage);
        } else if (error.request) {
          // La petición fue hecha pero no se recibió respuesta
          throw new Error('No se pudo conectar con el servidor');
        }
      }
      // Algo pasó al configurar la petición
      throw new Error('Error al procesar la solicitud');
    }
  }

  static async createOrder(orderData: CreateOrderRequest): Promise<CreateOrderResponse> {
    try {
      const response: AxiosResponse<CreateOrderResponse> = await api.post('/api/Orders', orderData);
      return response.data;
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        if (error.response) {
          // El servidor respondió con un status diferente a 2xx
          const status = error.response.status;
          const message = error.response.data?.message;
          
          if (status === 403) {
            throw new Error('No tienes permisos para crear órdenes');
          } else if (status === 401) {
            throw new Error('Tu sesión ha expirado. Por favor, inicia sesión nuevamente');
          } else if (status === 400) {
            throw new Error(message || 'Los datos de la orden no son válidos');
          } else {
            const errorMessage = message || 'Error al crear la orden';
            throw new Error(errorMessage);
          }
        } else if (error.request) {
          // La petición fue hecha pero no se recibió respuesta
          throw new Error('No se pudo conectar con el servidor');
        }
      }
      // Algo pasó al configurar la petición
      throw new Error('Error al procesar la solicitud de creación');
    }
  }

  static async getOrderById(id: number): Promise<OrderWithDetails> {
    try {
      const response: AxiosResponse<OrderWithDetails> = await api.get(`/api/Orders/${id}`);
      return response.data;
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        if (error.response) {
          // El servidor respondió con un status diferente a 2xx
          const status = error.response.status;
          const message = error.response.data?.message;
          
          if (status === 403) {
            throw new Error('No tienes permisos para ver esta orden');
          } else if (status === 404) {
            throw new Error('La orden no existe');
          } else if (status === 401) {
            throw new Error('Tu sesión ha expirado. Por favor, inicia sesión nuevamente');
          } else {
            const errorMessage = message || 'Error al cargar la orden';
            throw new Error(errorMessage);
          }
        } else if (error.request) {
          // La petición fue hecha pero no se recibió respuesta
          throw new Error('No se pudo conectar con el servidor');
        }
      }
      // Algo pasó al configurar la petición
      throw new Error('Error al procesar la solicitud');
    }
  }

  static async updateOrder(id: number, orderData: UpdateOrderRequest): Promise<UpdateOrderResponse> {
    try {
      const response: AxiosResponse<UpdateOrderResponse> = await api.put(`/api/Orders/${id}`, orderData);
      return response.data;
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        if (error.response) {
          // El servidor respondió con un status diferente a 2xx
          const status = error.response.status;
          const message = error.response.data?.message;
          
          if (status === 403) {
            throw new Error('No tienes permisos para actualizar esta orden');
          } else if (status === 404) {
            throw new Error('La orden no existe');
          } else if (status === 401) {
            throw new Error('Tu sesión ha expirado. Por favor, inicia sesión nuevamente');
          } else if (status === 400) {
            throw new Error(message || 'Los datos de la orden no son válidos');
          } else {
            const errorMessage = message || 'Error al actualizar la orden';
            throw new Error(errorMessage);
          }
        } else if (error.request) {
          // La petición fue hecha pero no se recibió respuesta
          throw new Error('No se pudo conectar con el servidor');
        }
      }
      // Algo pasó al configurar la petición
      throw new Error('Error al procesar la solicitud de actualización');
    }
  }

  static async deleteOrder(id: number): Promise<void> {
    try {
      await api.delete(`/api/Orders/${id}`);
      // Si llegamos aquí, la eliminación fue exitosa (status 204)
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        if (error.response) {
          // El servidor respondió con un status diferente a 2xx
          const status = error.response.status;
          const message = error.response.data?.message;
          
          if (status === 403) {
            throw new Error('No tienes permisos para eliminar esta orden');
          } else if (status === 404) {
            throw new Error('La orden no existe o ya fue eliminada');
          } else if (status === 401) {
            throw new Error('Tu sesión ha expirado. Por favor, inicia sesión nuevamente');
          } else {
            const errorMessage = message || 'Error al eliminar la orden';
            throw new Error(errorMessage);
          }
        } else if (error.request) {
          // La petición fue hecha pero no se recibió respuesta
          throw new Error('No se pudo conectar con el servidor');
        }
      }
      // Algo pasó al configurar la petición
      throw new Error('Error al procesar la solicitud de eliminación');
    }
  }
}

export default OrderService;