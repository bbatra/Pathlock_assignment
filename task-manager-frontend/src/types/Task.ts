export interface TaskItem {
  id: number;
  description: string;
  isCompleted: boolean;
}

export type TaskFilter = 'all' | 'active' | 'completed';

