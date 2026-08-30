import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import {
  CreateWorkItemRequest,
  MoveWorkItemRequest,
  Priority,
  WorkItem,
  WorkItemStatus,
  WorkItemSummary
} from '@app/core/models/index';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class WorkItemService {
  private readonly http = inject(HttpClient);

  private base(projectId: string) {
    return `${environment.apiUrl}/projects/${projectId}/workitems`;
  }

  searchWorkItems(
    projectId: string,
    filters: {
      search?: string;
      status?: WorkItemStatus;
      priority?: Priority;
      assigneeId?: string;
    } = {}
  ) {
    let params = new HttpParams();
    if (filters.search)     params = params.set('search', filters.search);
    if (filters.status)     params = params.set('status', filters.status);
    if (filters.priority)   params = params.set('priority', filters.priority);
    if (filters.assigneeId) params = params.set('assigneeId', filters.assigneeId);

    return this.http.get<WorkItemSummary[]>(this.base(projectId), { params });
  }

  getWorkItem(projectId: string, id: string) {
    return this.http.get<WorkItem>(`${this.base(projectId)}/${id}`);
  }

  createWorkItem(projectId: string, request: CreateWorkItemRequest) {
    return this.http.post<string>(this.base(projectId), request);
  }

  moveWorkItem(projectId: string, id: string, request: MoveWorkItemRequest) {
    return this.http.patch<void>(`${this.base(projectId)}/${id}/move`, request);
  }

  assignWorkItem(projectId: string, id: string, assigneeId: string | null) {
    return this.http.patch<void>(`${this.base(projectId)}/${id}/assign`, { assigneeId });
  }
}
