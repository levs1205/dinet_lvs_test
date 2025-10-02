import axios, { type AxiosResponse } from 'axios';
import type { LoginRequest, LoginResponse, ApiError } from '../types';
import { config } from '../config';

const API_BASE_URL = config.apiBaseUrl;

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export class AuthService {
  static async login(credentials: LoginRequest): Promise<LoginResponse> {
    try {
      const response: AxiosResponse<LoginResponse> = await api.post('/api/Auth/login', credentials);
      return response.data;
    } catch (error: unknown) {
      if (axios.isAxiosError(error)) {
        if (error.response) {
          // El servidor respondió con un status diferente a 2xx
          const apiError: ApiError = error.response.data;
          throw new Error(apiError.message || 'Error al iniciar sesión');
        } else if (error.request) {
          // La petición fue hecha pero no se recibió respuesta
          throw new Error('No se pudo conectar con el servidor');
        }
      }
      // Algo pasó al configurar la petición
      throw new Error('Error al procesar la solicitud');
    }
  }

  static setAuthToken(token: string): void {
    api.defaults.headers.common['Authorization'] = `Bearer ${token}`;
  }

  static removeAuthToken(): void {
    delete api.defaults.headers.common['Authorization'];
  }

  static saveUserToStorage(user: LoginResponse): void {
    localStorage.setItem('user', JSON.stringify(user));
    this.setAuthToken(user.token);
  }

  static getUserFromStorage(): LoginResponse | null {
    const userStr = localStorage.getItem('user');
    if (userStr) {
      const user = JSON.parse(userStr);
      // Verificar si el token no ha expirado
      if (new Date(user.expiresAt) > new Date()) {
        this.setAuthToken(user.token);
        return user;
      } else {
        // Token expirado, remover del storage
        this.removeUserFromStorage();
      }
    }
    return null;
  }

  static removeUserFromStorage(): void {
    localStorage.removeItem('user');
    this.removeAuthToken();
  }

  static isTokenExpired(expiresAt: string): boolean {
    return new Date(expiresAt) <= new Date();
  }
}

export default AuthService;