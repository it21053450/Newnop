import api from './client';
import type { ApiResponse, Project } from '../types';

export const getProjects = () =>
  api.get<ApiResponse<Project[]>>('/projects');

export const getProject = (id: string) =>
  api.get<ApiResponse<Project>>(`/projects/${id}`);

export const createProject = (name: string, description?: string) =>
  api.post<ApiResponse<Project>>('/projects', { name, description });

export const updateProject = (id: string, name: string, description?: string) =>
  api.put<ApiResponse<Project>>(`/projects/${id}`, { name, description });

export const deleteProject = (id: string) =>
  api.delete(`/projects/${id}`);

export const addMember = (projectId: string, userId: string) =>
  api.post(`/projects/${projectId}/members/${userId}`);

export const removeMember = (projectId: string, userId: string) =>
  api.delete(`/projects/${projectId}/members/${userId}`);
