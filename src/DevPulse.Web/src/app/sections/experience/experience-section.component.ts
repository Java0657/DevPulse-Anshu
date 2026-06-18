import { Component, inject, signal } from '@angular/core';
import { SectionHeadingComponent } from '../../shared/section-heading/section-heading.component';
import { PortfolioApiService } from '../../core/services/portfolio-api.service';
import { Experience } from '../../core/models/portfolio.models';

@Component({
  selector: 'app-experience-section',
  standalone: true,
  imports: [SectionHeadingComponent],
  templateUrl: './experience-section.component.html',
  styleUrl: './experience-section.component.scss'
})
export class ExperienceSectionComponent {
  private readonly api = inject(PortfolioApiService);

  readonly experiences = signal<Experience[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');

  constructor() {
    this.api.getExperience().subscribe({
      next: items => {
        this.experiences.set(items);
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Unable to load experience from API.');
        this.loading.set(false);
      }
    });
  }

  formatPeriod(item: Experience): string {
    const start = new Date(item.startDate).toLocaleDateString('en-US', {
      month: 'short',
      year: 'numeric'
    });

    if (item.isCurrent) return `${start} — Present`;

    const end = item.endDate
      ? new Date(item.endDate).toLocaleDateString('en-US', { month: 'short', year: 'numeric' })
      : '';

    return `${start} — ${end}`;
  }
}
