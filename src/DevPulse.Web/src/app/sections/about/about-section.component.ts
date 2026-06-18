import { Component } from '@angular/core';
import { SectionHeadingComponent } from '../../shared/section-heading/section-heading.component';
import { PROFILE } from '../../core/constants/profile.constants';

@Component({
  selector: 'app-about-section',
  standalone: true,
  imports: [SectionHeadingComponent],
  templateUrl: './about-section.component.html',
  styleUrl: './about-section.component.scss'
})
export class AboutSectionComponent {
  readonly profile = PROFILE;

  readonly highlights = [
    { label: 'Backend', value: 'ASP.NET Core, REST APIs, JWT, SignalR' },
    { label: 'Frontend', value: 'Angular, TypeScript, HTML5/CSS3' },
    { label: 'Database', value: 'SQL Server, EF Core, ADO.NET, SPs' },
    { label: 'Tools', value: 'Git, Swagger, Postman, VS 2022' }
  ];
}
