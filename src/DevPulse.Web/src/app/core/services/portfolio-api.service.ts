import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../../environments/environment';
import {
  ApiResponse,
  ContactForm,
  Experience,
  Project,
  Skill
} from '../models/portfolio.models';

@Injectable({ providedIn: 'root' })
export class PortfolioApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiUrl;

  getProjects(): Observable<Project[]> {
    return this.http
      .get<ApiResponse<Project[]>>(`${this.baseUrl}/projects`)
      .pipe(map(res => res.data ?? []));
  }

  getSkills(category?: string): Observable<Skill[]> {
    const url = category
      ? `${this.baseUrl}/skills?category=${encodeURIComponent(category)}`
      : `${this.baseUrl}/skills`;

    return this.http
      .get<ApiResponse<Skill[]>>(url)
      .pipe(map(res => res.data ?? []));
  }

  getExperience(): Observable<Experience[]> {
    return this.http
      .get<ApiResponse<Experience[]>>(`${this.baseUrl}/experience`)
      .pipe(map(res => res.data ?? []));
  }

  submitContact(form: ContactForm): Observable<string> {
    return this.http
      .post<ApiResponse<unknown>>(`${this.baseUrl}/contact`, form)
      .pipe(map(res => res.message));
  }

  trackVisit(pagePath: string): Observable<void> {
    return this.http
      .post<ApiResponse<unknown>>(`${this.baseUrl}/analytics/track`, { pagePath })
      .pipe(map(() => undefined));
  }
}
