import {
  Component,
  ElementRef,
  OnDestroy,
  inject,
  signal,
  viewChild
} from '@angular/core';
import * as Highcharts from 'highcharts';
import { SectionHeadingComponent } from '../../shared/section-heading/section-heading.component';
import { PortfolioApiService } from '../../core/services/portfolio-api.service';
import { Skill } from '../../core/models/portfolio.models';
import { SKILL_CATEGORIES } from '../../core/constants/profile.constants';

@Component({
  selector: 'app-skills-section',
  standalone: true,
  imports: [SectionHeadingComponent],
  templateUrl: './skills-section.component.html',
  styleUrl: './skills-section.component.scss'
})
export class SkillsSectionComponent implements OnDestroy {
  private readonly chartContainer = viewChild<ElementRef<HTMLDivElement>>('chartContainer');
  private readonly api = inject(PortfolioApiService);
  private chart?: Highcharts.Chart;

  readonly skills = signal<Skill[]>([]);
  readonly loading = signal(true);
  readonly error = signal('');
  readonly categories = SKILL_CATEGORIES;
  activeCategory = 'All';

  constructor() {
    this.api.getSkills().subscribe({
      next: skills => {
        this.skills.set(skills);
        this.loading.set(false);
        setTimeout(() => this.renderChart(skills));
      },
      error: () => {
        this.error.set('Unable to load skills from API.');
        this.loading.set(false);
      }
    });
  }

  ngOnDestroy(): void {
    this.chart?.destroy();
  }

  filterCategory(category: string): void {
    this.activeCategory = category;
    const data = category === 'All'
      ? this.skills()
      : this.skills().filter(s => s.category === category);

    setTimeout(() => this.renderChart(data));
  }

  skillsByCategory(category: string): Skill[] {
    return this.skills().filter(s => s.category === category);
  }

  private renderChart(skills: Skill[]): void {
    const container = this.chartContainer()?.nativeElement;
    if (!container || skills.length === 0) return;

    this.chart?.destroy();

    const sorted = [...skills].sort((a, b) => b.proficiencyLevel - a.proficiencyLevel).slice(0, 8);

    this.chart = Highcharts.chart(container, {
      chart: {
        type: 'column',
        backgroundColor: 'transparent',
        height: 320
      },
      title: { text: undefined },
      credits: { enabled: false },
      xAxis: {
        categories: sorted.map(s => s.name),
        labels: { style: { color: '#94a3b8' } },
        lineColor: '#334155',
        tickColor: '#334155'
      },
      yAxis: {
        min: 0,
        max: 100,
        title: { text: 'Proficiency %', style: { color: '#94a3b8' } },
        labels: { style: { color: '#94a3b8' } },
        gridLineColor: '#1e293b'
      },
      legend: { enabled: false },
      tooltip: {
        backgroundColor: '#1e293b',
        borderColor: '#334155',
        style: { color: '#f8fafc' }
      },
      series: [{
        type: 'column',
        name: 'Proficiency',
        data: sorted.map(s => s.proficiencyLevel),
        color: '#3b82f6',
        borderRadius: 6
      }]
    });
  }
}
