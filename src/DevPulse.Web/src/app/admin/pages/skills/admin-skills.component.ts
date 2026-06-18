import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { CreateSkill, Skill } from '../../../core/models/portfolio.models';

@Component({
  selector: 'app-admin-skills',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './admin-skills.component.html',
  styleUrl: './admin-skills.component.scss'
})
export class AdminSkillsComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  readonly items = signal<Skill[]>([]);
  editingId: number | null = null;

  form: CreateSkill = { name: '', category: 'Backend', proficiencyLevel: 80, displayOrder: 0 };

  ngOnInit(): void {
    this.api.getSkills().subscribe(items => this.items.set(items));
  }

  edit(item: Skill): void {
    this.editingId = item.id;
    this.form = {
      name: item.name,
      category: item.category,
      proficiencyLevel: item.proficiencyLevel,
      displayOrder: item.displayOrder,
      iconClass: item.iconClass
    };
  }

  save(): void {
    const req = this.editingId
      ? this.api.updateSkill(this.editingId, this.form)
      : this.api.createSkill(this.form);

    req.subscribe(() => {
      this.editingId = null;
      this.form = { name: '', category: 'Backend', proficiencyLevel: 80, displayOrder: 0 };
      this.api.getSkills().subscribe(items => this.items.set(items));
    });
  }

  remove(id: number): void {
    this.api.deleteSkill(id).subscribe(() =>
      this.api.getSkills().subscribe(items => this.items.set(items)));
  }
}
