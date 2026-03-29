import api from './client';
import type { ApiResponse, User } from '../types';

export const getUsers = () =>
  api.get<ApiResponse<User[]>>('/users');

export const getMe = () =>
  api.get<ApiResponse<User>>('/users/me');
