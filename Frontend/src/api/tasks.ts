import api from './client';
import type { ApiResponse, Task, PagedResult } from '../types';

export interface TaskQueryParams {
  status?: number;
  priority?: number;
  assigneeId?: string;
  isArchived?: boolean;
  sortBy?: string;
  sortDescending?: boolean;
  page?: number;
  pageSize?: number;
}

export const getTasks = (projectId: string, params?: TaskQueryParams) =>
  api.get<ApiResponse<PagedResult<Task>>>(`/projects/${projectId}/tasks`, { params });

export const getTask = (projectId: string, taskId: string) =>
  api.get<ApiResponse<Task>>(`/projects/${projectId}/tasks/${taskId}`);

export const createTask = (
  projectId: string,
  data: { title: string; description?: string; priority: number; assigneeId?: string; dueDate?: string }
) => api.post<ApiResponse<Task>>(`/projects/${projectId}/tasks`, data);

export const updateTask = (
  projectId: string,
  taskId: string,
  data: { title: string; description?: string; priority: number; assigneeId?: string; dueDate?: string }
) => api.put<ApiResponse<Task>>(`/projects/${projectId}/tasks/${taskId}`, data);

export const updateTaskStatus = (projectId: string, taskId: string, status: number) =>
  api.patch<ApiResponse<Task>>(`/projects/${projectId}/tasks/${taskId}/status`, { status });

export const archiveTask = (projectId: string, taskId: string) =>
  api.post<ApiResponse<Task>>(`/projects/${projectId}/tasks/${taskId}/archive`);

export const unarchiveTask = (projectId: string, taskId: string) =>
  api.post<ApiResponse<Task>>(`/projects/${projectId}/tasks/${taskId}/unarchive`);

export const deleteTask = (projectId: string, taskId: string) =>
  api.delete(`/projects/${projectId}/tasks/${taskId}`);
