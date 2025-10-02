import React, { useState, useEffect, type ReactNode } from 'react';
import type { AuthContextType, LoginRequest, User } from '../types';
import { AuthService } from '../services';
import { AuthContext } from './AuthContextBase';

interface AuthProviderProps {
  children: ReactNode;
}

export const AuthProvider: React.FC<AuthProviderProps> = ({ children }) => {
  const [user, setUser] = useState<User | null>(null);
  const [isLoading, setIsLoading] = useState(true);

  useEffect(() => {
    // Verificar si hay un usuario guardado en localStorage al cargar la aplicación
    const savedUser = AuthService.getUserFromStorage();
    if (savedUser) {
      setUser({
        username: savedUser.username,
        role: savedUser.role,
        token: savedUser.token,
        expiresAt: savedUser.expiresAt,
      });
    }
    setIsLoading(false);
  }, []);

  const login = async (credentials: LoginRequest): Promise<void> => {
    setIsLoading(true);
    try {
      const response = await AuthService.login(credentials);
      
      const userData: User = {
        username: response.username,
        role: response.role,
        token: response.token,
        expiresAt: response.expiresAt,
      };

      setUser(userData);
      AuthService.saveUserToStorage(response);
    } finally {
      setIsLoading(false);
    }
  };

  const logout = (): void => {
    setUser(null);
    AuthService.removeUserFromStorage();
  };

  const isAuthenticated = !!user && !AuthService.isTokenExpired(user.expiresAt);

  const contextValue: AuthContextType = {
    user,
    login,
    logout,
    isAuthenticated,
    isLoading,
  };

  return (
    <AuthContext.Provider value={contextValue}>
      {children}
    </AuthContext.Provider>
  );
};