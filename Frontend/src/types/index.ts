// Shared TypeScript types mirroring the backend DTOs

export type UserRole = 'Admin' | 'Member';

export interface AuthResponse {
  token: string;
  email: string;
  name: string;
  role: UserRole;
  expiresAt: string;
}

export interface User {
  id: string;
  name: string;
  email: string;
  role: UserRole;
  createdAt: string;
}

export interface Project {
  id: string;
  name: string;
  description?: string;
  ownerId: string;
  ownerName: string;
  createdAt: string;
  taskCount: number;
  members: ProjectMember[];
}

export interface ProjectMember {
  userId: string;
  name: string;
  email: string;
  joinedAt: string;
}

export type TaskStatus = 'ToDo' | 'InProgress' | 'Done' | 'Cancelled';
export type TaskPriority = 'Low' | 'Medium' | 'High' | 'Critical';

export interface Task {
  id: string;
  title: string;
  description?: string;
  status: number;
  statusName: TaskStatus;
  priority: number;
  priorityName: TaskPriority;
  dueDate?: string;
  isArchived: boolean;
  archivedAt?: string;
  createdAt: string;
  updatedAt: string;
  projectId: string;
  projectName: string;
  createdById: string;
  createdByName: string;
  assigneeId?: string;
  assigneeName?: string;
}

export interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface ApiResponse<T> {
  success: boolean;
  data?: T;
  message?: string;
  errors?: string[];
}
