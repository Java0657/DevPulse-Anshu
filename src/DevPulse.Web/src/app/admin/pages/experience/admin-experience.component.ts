import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CreateExperience, Experience } from '../../../core/models/portfolio.models';

@Component({
  selector: 'app-admin-experience',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin-experience.component.html',
  styleUrl: './admin-experience.component.scss'
})
export class AdminExperienceComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  readonly items = signal<Experience[]>([]);
  editingId: number | null = null;

  form: CreateExperience = {
    company: '',
    role: '',
    description: '',
    startDate: new Date().toISOString().slice(0, 10),
    isCurrent: true,
    displayOrder: 0
  };

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getExperience().subscribe(items => this.items.set(items));
  }

  edit(item: Experience): void {
    this.editingId = item.id;
    this.form = {
      company: item.company,
      role: item.role,
      description: item.description,
      startDate: item.startDate.slice(0, 10),
      endDate: item.endDate?.slice(0, 10),
      isCurrent: item.isCurrent,
      displayOrder: item.displayOrder
    };
  }

  save(): void {
    const req = this.editingId
      ? this.api.updateExperience(this.editingId, this.form)
      : this.api.createExperience(this.form);

    req.subscribe(() => {
      this.editingId = null;
      this.load();
    });
  }

  remove(id: number): void {
    this.api.deleteExperience(id).subscribe(() => this.load());
  }
}
