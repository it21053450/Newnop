import api from './client';
import type { ApiResponse, AuthResponse } from '../types';

export const register = (name: string, email: string, password: string) =>
  api.post<ApiResponse<AuthResponse>>('/auth/register', { name, email, password });

export const login = (email: string, password: string) =>
  api.post<ApiResponse<AuthResponse>>('/auth/login', { email, password });
