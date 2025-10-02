export interface Order {
  id: number;
  date: string;
  customer: string;
  total: number;
  createdAt: string;
  updatedAt: string;
}

export interface OrderDetail {
  id?: number; // Opcional para nuevos detalles
  product: string;
  quantity: number;
  unitPrice: number;
  subtotal?: number; // Calculado automáticamente
}

export interface CreateOrderRequest {
  customer: string;
  date: string; // ISO string
  details: Omit<OrderDetail, 'id' | 'subtotal'>[];
}

export interface CreateOrderResponse {
  id: number;
  date: string;
  customer: string;
  total: number;
  details: OrderDetail[];
  createdAt: string;
  updatedAt: string;
}

export interface OrderWithDetails {
  id: number;
  date: string;
  customer: string;
  total: number;
  details: OrderDetail[];
  createdAt: string;
  updatedAt: string;
}

export interface UpdateOrderRequest {
  customer: string;
  date: string; // ISO string
  details: OrderDetail[]; // Incluye id para detalles existentes, id=0 para nuevos
}

export interface UpdateOrderResponse {
  id: number;
  date: string;
  customer: string;
  total: number;
  details: OrderDetail[];
  createdAt: string;
  updatedAt: string;
}

export interface OrdersFilters {
  pageNumber: number;
  pageSize: number;
  customer: string;
  startDate: string;
  endDate: string;
}

export interface PaginatedResponse<T> {
  items: T[];
  pageNumber: number;
  pageSize: number;
  totalPages: number;
  totalCount: number;
  hasPreviousPage: boolean;
  hasNextPage: boolean;
}

export type OrdersResponse = PaginatedResponse<Order>;