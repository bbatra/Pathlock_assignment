import axios from 'axios';
import type { TaskItem } from '../types/Task';

const API_BASE_URL = 'https://localhost:7093/api';

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
});

export const taskApi = {
  getAllTasks: async (): Promise<TaskItem[]> => {
    const response = await api.get<TaskItem[]>('/tasks');
    return response.data;
  },

  createTask: async (description: string): Promise<TaskItem> => {
    const response = await api.post<TaskItem>('/tasks', { description });
    return response.data;
  },

  toggleTask: async (id: number): Promise<TaskItem> => {
    const response = await api.put<TaskItem>(`/tasks/${id}/toggle`);
    return response.data;
  },

  deleteTask: async (id: number): Promise<void> => {
    await api.delete(`/tasks/${id}`);
  },
};

export default api;

