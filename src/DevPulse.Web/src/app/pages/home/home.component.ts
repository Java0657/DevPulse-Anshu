import { Component, OnInit, inject } from '@angular/core';
import { HeroSectionComponent } from '../../sections/hero/hero-section.component';
import { AboutSectionComponent } from '../../sections/about/about-section.component';
import { SkillsSectionComponent } from '../../sections/skills/skills-section.component';
import { ProjectsSectionComponent } from '../../sections/projects/projects-section.component';
import { ExperienceSectionComponent } from '../../sections/experience/experience-section.component';
import { ContactSectionComponent } from '../../sections/contact/contact-section.component';
import { PortfolioApiService } from '../../core/services/portfolio-api.service';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    HeroSectionComponent,
    AboutSectionComponent,
    SkillsSectionComponent,
    ProjectsSectionComponent,
    ExperienceSectionComponent,
    ContactSectionComponent
  ],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent implements OnInit {
  private readonly api = inject(PortfolioApiService);

  ngOnInit(): void {
    this.api.trackVisit('/home').subscribe({ error: () => undefined });
  }
}
