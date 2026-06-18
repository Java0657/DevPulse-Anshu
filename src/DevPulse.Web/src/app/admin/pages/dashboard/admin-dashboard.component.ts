import {
  AfterViewInit,
  Component,
  ElementRef,
  OnInit,
  inject,
  signal,
  viewChild
} from '@angular/core';
import * as Highcharts from 'highcharts';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { SignalrService } from '../../../core/services/signalr.service';
import {
  DashboardAnalytics,
  DailyVisitStat,
  ProjectViewCount,
  SkillDistribution
} from '../../../core/models/portfolio.models';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  templateUrl: './admin-dashboard.component.html',
  styleUrl: './admin-dashboard.component.scss'
})
export class AdminDashboardComponent implements OnInit, AfterViewInit {
  private readonly api = inject(AdminApiService);
  private readonly signalr = inject(SignalrService);

  private readonly visitsChartEl = viewChild<ElementRef<HTMLDivElement>>('visitsChart');
  private readonly skillsChartEl = viewChild<ElementRef<HTMLDivElement>>('skillsChart');
  private readonly projectsChartEl = viewChild<ElementRef<HTMLDivElement>>('projectsChart');

  readonly stats = signal<DashboardAnalytics | null>(null);
  readonly liveVisitors = this.signalr.liveVisitors;
  readonly loading = signal(true);

  private visitsData: DailyVisitStat[] = [];
  private skillsData: SkillDistribution[] = [];
  private projectsData: ProjectViewCount[] = [];

  ngOnInit(): void {
    this.api.getDashboard().subscribe({
      next: stats => {
        this.stats.set(stats);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.api.getVisitorStats(14).subscribe(data => {
      this.visitsData = data;
      setTimeout(() => this.renderVisitsChart());
    });

    this.api.getSkillDistribution().subscribe(data => {
      this.skillsData = data;
      setTimeout(() => this.renderSkillsChart());
    });

    this.api.getProjectViews(5).subscribe(data => {
      this.projectsData = data;
      setTimeout(() => this.renderProjectsChart());
    });
  }

  ngAfterViewInit(): void {
    setTimeout(() => {
      this.renderVisitsChart();
      this.renderSkillsChart();
      this.renderProjectsChart();
    });
  }

  private renderVisitsChart(): void {
    const el = this.visitsChartEl()?.nativeElement;
    if (!el || !this.visitsData.length) return;

    Highcharts.chart(el, {
      chart: { type: 'areaspline', backgroundColor: 'transparent', height: 280 },
      title: { text: undefined },
      credits: { enabled: false },
      xAxis: {
        categories: this.visitsData.map(v => new Date(v.visitDate).toLocaleDateString()),
        labels: { style: { color: '#94a3b8' } }
      },
      yAxis: {
        title: { text: 'Visits', style: { color: '#94a3b8' } },
        labels: { style: { color: '#94a3b8' } },
        gridLineColor: '#1e293b'
      },
      legend: { enabled: false },
      series: [{
        type: 'areaspline',
        name: 'Visits',
        data: this.visitsData.map(v => v.visitCount),
        color: '#3b82f6',
        fillColor: 'rgba(59,130,246,0.15)'
      }]
    });
  }

  private renderSkillsChart(): void {
    const el = this.skillsChartEl()?.nativeElement;
    if (!el || !this.skillsData.length) return;

    Highcharts.chart(el, {
      chart: { type: 'pie', backgroundColor: 'transparent', height: 280 },
      title: { text: undefined },
      credits: { enabled: false },
      plotOptions: { pie: { innerSize: '55%' } },
      series: [{
        type: 'pie',
        name: 'Skills',
        data: this.skillsData.map(s => ({ name: s.category, y: s.skillCount }))
      }]
    });
  }

  private renderProjectsChart(): void {
    const el = this.projectsChartEl()?.nativeElement;
    if (!el || !this.projectsData.length) return;

    Highcharts.chart(el, {
      chart: { type: 'bar', backgroundColor: 'transparent', height: 280 },
      title: { text: undefined },
      credits: { enabled: false },
      xAxis: {
        categories: this.projectsData.map(p => p.title),
        labels: { style: { color: '#94a3b8' } }
      },
      yAxis: {
        title: { text: 'Views', style: { color: '#94a3b8' } },
        labels: { style: { color: '#94a3b8' } },
        gridLineColor: '#1e293b'
      },
      legend: { enabled: false },
      series: [{
        type: 'bar',
        name: 'Views',
        data: this.projectsData.map(p => p.viewCount),
        color: '#06b6d4'
      }]
    });
  }
}
