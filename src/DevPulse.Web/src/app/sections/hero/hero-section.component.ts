import { Component } from '@angular/core';
import { PROFILE } from '../../core/constants/profile.constants';

@Component({
  selector: 'app-hero-section',
  standalone: true,
  templateUrl: './hero-section.component.html',
  styleUrl: './hero-section.component.scss'
})
export class HeroSectionComponent {
  readonly profile = PROFILE;
  readonly codeSnippet = `public class Anshu
{
  public string Stack = "ASP.NET Core + Angular";
  public string[] Skills = {
    "C#", "REST API", "JWT",
    "EF Core", "SQL Server", "SignalR"
  };
  public bool AvailableForWork = true;
}`;
}
