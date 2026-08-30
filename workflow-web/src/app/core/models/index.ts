// ─── Auth ─────────────────────────────────────────────────────────────────────

export interface LoginRequest {
  email: string;
  password: string;
}

export interface RegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
}

export interface AuthUser {
  id: string;
  fullName: string;
  email: string;
  role: UserRole;
}

export interface LoginResponse {
  token: string;
  user: AuthUser;
}

export type UserRole = 'Viewer' | 'Developer' | 'ProjectManager' | 'Admin';

// ─── Projects ─────────────────────────────────────────────────────────────────

export interface Project {
  id: string;
  name: string;
  description?: string;
  key: string;
  status: ProjectStatus;
  ownerId: string;
  ownerName: string;
  membersCount: number;
  workItemsCount: number;
  createdAt: string;
}

export interface ProjectSummary {
  id: string;
  name: string;
  key: string;
  status: ProjectStatus;
  workItemsCount: number;
  createdAt: string;
}

export interface CreateProjectRequest {
  name: string;
  description?: string;
}

export type ProjectStatus = 'Active' | 'Archived' | 'Completed';

// ─── Work Items ───────────────────────────────────────────────────────────────

export interface WorkItem {
  id: string;
  title: string;
  description?: string;
  status: WorkItemStatus;
  priority: Priority;
  dueDate?: string;
  projectId: string;
  reporterId: string;
  reporterName: string;
  assigneeId?: string;
  assigneeName?: string;
  commentsCount: number;
  createdAt: string;
  updatedAt?: string;
}

export interface WorkItemSummary {
  id: string;
  title: string;
  status: WorkItemStatus;
  priority: Priority;
  dueDate?: string;
  assigneeId?: string;
  assigneeName?: string;
}

export interface CreateWorkItemRequest {
  title: string;
  description?: string;
  priority: Priority;
  assigneeId?: string;
  dueDate?: string;
}

export interface MoveWorkItemRequest {
  newStatus: WorkItemStatus;
}

export type WorkItemStatus = 'Backlog' | 'Todo' | 'InProgress' | 'Review' | 'Done';
export type Priority = 'Low' | 'Medium' | 'High' | 'Critical';

// ─── Kanban column config ─────────────────────────────────────────────────────

export interface KanbanColumn {
  status: WorkItemStatus;
  label: string;
  color: string;
}

export const KANBAN_COLUMNS: KanbanColumn[] = [
  { status: 'Backlog',    label: 'Backlog',      color: '#9e9e9e' },
  { status: 'Todo',       label: 'To Do',        color: '#2196f3' },
  { status: 'InProgress', label: 'In Progress',  color: '#ff9800' },
  { status: 'Review',     label: 'Review',       color: '#9c27b0' },
  { status: 'Done',       label: 'Done',         color: '#4caf50' },
];

export const PRIORITY_CONFIG: Record<Priority, { label: string; color: string; icon: string }> = {
  Low:      { label: 'Low',      color: '#4caf50', icon: 'arrow_downward' },
  Medium:   { label: 'Medium',   color: '#ff9800', icon: 'remove'         },
  High:     { label: 'High',     color: '#f44336', icon: 'arrow_upward'   },
  Critical: { label: 'Critical', color: '#9c27b0', icon: 'priority_high'  },
};
