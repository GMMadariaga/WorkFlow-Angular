import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { CreateProjectRequest, Project, ProjectSummary } from '@app/core/models/index';
import { environment } from '@env/environment';

@Injectable({ providedIn: 'root' })
export class ProjectService {
  private readonly http = inject(HttpClient);
  private readonly base = `${environment.apiUrl}/projects`;

  getProjects() {
    return this.http.get<ProjectSummary[]>(this.base);
  }

  getProject(id: string) {
    return this.http.get<Project>(`${this.base}/${id}`);
  }

  createProject(request: CreateProjectRequest) {
    return this.http.post<{ id: string; name: string; key: string }>(this.base, request);
  }

  updateProject(id: string, request: CreateProjectRequest) {
    return this.http.put<void>(`${this.base}/${id}`, request);
  }

  archiveProject(id: string) {
    return this.http.patch<void>(`${this.base}/${id}/archive`, {});
  }
}
