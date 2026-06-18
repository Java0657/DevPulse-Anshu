import { Component, inject, signal } from '@angular/core';
import { SectionHeadingComponent } from '../../shared/section-heading/section-heading.component';
import { PortfolioApiService } from '../../core/services/portfolio-api.service';
import { Project } from '../../core/models/portfolio.models';

@Component({
  selector: 'app-projects-section',
  standalone: true,
  imports: [SectionHeadingComponent],
  templateUrl: './projects-section.component.html',
  styleUrl: './projects-section.component.scss'
})
export class ProjectsSectionComponent {
  private readonly api = inject(PortfolioApiService);

  readonly projects = signal<Project[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');
  activeFilter = 'All';

  constructor() {
    this.api.getProjects().subscribe({
      next: projects => {
        this.projects.set(projects);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Unable to load projects from API.');
        this.loading.set(false);
      }
    });
  }

  get categories(): string[] {
    return ['All', ...new Set(this.projects().map(p => p.category))];
  }

  get filteredProjects(): Project[] {
    if (this.activeFilter === 'All') return this.projects();
    return this.projects().filter(p => p.category === this.activeFilter);
  }

  techList(technologies: string): string[] {
    return technologies.split(',').map(t => t.trim()).filter(Boolean);
  }
}
