import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CreateProject, Project } from '../../../core/models/portfolio.models';

@Component({
  selector: 'app-admin-projects',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin-projects.component.html',
  styleUrl: './admin-projects.component.scss'
})
export class AdminProjectsComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  readonly items = signal<Project[]>([]);
  readonly message = signal('');
  editingId: number | null = null;

  form: CreateProject = this.emptyForm();

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getProjects().subscribe(items => this.items.set(items));
  }

  edit(item: Project): void {
    this.editingId = item.id;
    this.form = {
      title: item.title,
      description: item.description,
      longDescription: item.longDescription,
      technologies: item.technologies,
      gitHubUrl: item.gitHubUrl,
      liveUrl: item.liveUrl,
      imageUrl: item.imageUrl,
      category: item.category,
      displayOrder: item.displayOrder,
      isFeatured: item.isFeatured,
      isPublished: item.isPublished
    };
  }

  reset(): void {
    this.editingId = null;
    this.form = this.emptyForm();
  }

  save(): void {
    const req = this.editingId
      ? this.api.updateProject(this.editingId, this.form)
      : this.api.createProject(this.form);

    req.subscribe({
      next: () => {
        this.message.set(this.editingId ? 'Project updated.' : 'Project created.');
        this.reset();
        this.load();
      }
    });
  }

  remove(id: number): void {
    if (!confirm('Delete this project?')) return;
    this.api.deleteProject(id).subscribe(() => this.load());
  }

  private emptyForm(): CreateProject {
    return {
      title: '',
      description: '',
      technologies: '',
      category: 'Full Stack',
      displayOrder: 0,
      isFeatured: false,
      isPublished: true
    };
  }
}
