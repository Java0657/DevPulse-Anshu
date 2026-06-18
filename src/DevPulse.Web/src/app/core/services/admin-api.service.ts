import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  ContactMessage,
  ContactSummary,
  CreateExperience,
  CreateProject,
  CreateSkill,
  DailyVisitStat,
  DashboardAnalytics,
  Experience,
  Project,
  ProjectViewCount,
  Skill,
  SkillDistribution
} from '../models/portfolio.models';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  getDashboard(): Observable<DashboardAnalytics> {
    return this.http.get<ApiResponse<DashboardAnalytics>>(`${this.baseUrl}/analytics/dashboard`)
      .pipe(map(r => r.data));
  }

  getVisitorStats(days = 14): Observable<DailyVisitStat[]> {
    return this.http.get<ApiResponse<DailyVisitStat[]>>(`${this.baseUrl}/analytics/visitor-stats?days=${days}`)
      .pipe(map(r => r.data ?? []));
  }

  getSkillDistribution(): Observable<SkillDistribution[]> {
    return this.http.get<ApiResponse<SkillDistribution[]>>(`${this.baseUrl}/analytics/skill-distribution`)
      .pipe(map(r => r.data ?? []));
  }

  getProjectViews(top = 5): Observable<ProjectViewCount[]> {
    return this.http.get<ApiResponse<ProjectViewCount[]>>(`${this.baseUrl}/analytics/project-views?top=${top}`)
      .pipe(map(r => r.data ?? []));
  }

  getContactSummary(): Observable<ContactSummary> {
    return this.http.get<ApiResponse<ContactSummary>>(`${this.baseUrl}/analytics/contact-summary`)
      .pipe(map(r => r.data));
  }

  // Projects
  getProjects(): Observable<Project[]> {
    return this.http.get<ApiResponse<Project[]>>(`${this.baseUrl}/projects?includeUnpublished=true`)
      .pipe(map(r => r.data ?? []));
  }

  createProject(dto: CreateProject): Observable<Project> {
    return this.http.post<ApiResponse<Project>>(`${this.baseUrl}/projects`, dto)
      .pipe(map(r => r.data));
  }

  updateProject(id: number, dto: CreateProject): Observable<Project> {
    return this.http.put<ApiResponse<Project>>(`${this.baseUrl}/projects/${id}`, dto)
      .pipe(map(r => r.data));
  }

  deleteProject(id: number): Observable<void> {
    return this.http.delete<ApiResponse<unknown>>(`${this.baseUrl}/projects/${id}`).pipe(map(() => undefined));
  }

  // Skills
  getSkills(): Observable<Skill[]> {
    return this.http.get<ApiResponse<Skill[]>>(`${this.baseUrl}/skills`).pipe(map(r => r.data ?? []));
  }

  createSkill(dto: CreateSkill): Observable<Skill> {
    return this.http.post<ApiResponse<Skill>>(`${this.baseUrl}/skills`, dto).pipe(map(r => r.data));
  }

  updateSkill(id: number, dto: CreateSkill): Observable<Skill> {
    return this.http.put<ApiResponse<Skill>>(`${this.baseUrl}/skills/${id}`, dto).pipe(map(r => r.data));
  }

  deleteSkill(id: number): Observable<void> {
    return this.http.delete<ApiResponse<unknown>>(`${this.baseUrl}/skills/${id}`).pipe(map(() => undefined));
  }

  // Experience
  getExperience(): Observable<Experience[]> {
    return this.http.get<ApiResponse<Experience[]>>(`${this.baseUrl}/experience`).pipe(map(r => r.data ?? []));
  }

  createExperience(dto: CreateExperience): Observable<Experience> {
    return this.http.post<ApiResponse<Experience>>(`${this.baseUrl}/experience`, dto).pipe(map(r => r.data));
  }

  updateExperience(id: number, dto: CreateExperience): Observable<Experience> {
    return this.http.put<ApiResponse<Experience>>(`${this.baseUrl}/experience/${id}`, dto).pipe(map(r => r.data));
  }

  deleteExperience(id: number): Observable<void> {
    return this.http.delete<ApiResponse<unknown>>(`${this.baseUrl}/experience/${id}`).pipe(map(() => undefined));
  }

  // Contact
  getContacts(unreadOnly = false): Observable<ContactMessage[]> {
    return this.http.get<ApiResponse<ContactMessage[]>>(`${this.baseUrl}/contact?unreadOnly=${unreadOnly}`)
      .pipe(map(r => r.data ?? []));
  }

  markContactRead(id: number): Observable<ContactMessage> {
    return this.http.patch<ApiResponse<ContactMessage>>(`${this.baseUrl}/contact/${id}/read`, {})
      .pipe(map(r => r.data));
  }

  deleteContact(id: number): Observable<void> {
    return this.http.delete<ApiResponse<unknown>>(`${this.baseUrl}/contact/${id}`).pipe(map(() => undefined));
  }
}
