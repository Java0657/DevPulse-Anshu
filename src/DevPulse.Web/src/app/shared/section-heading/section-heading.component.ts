import { Component, Input } from '@angular/core';

@Component({
  selector: 'app-section-heading',
  standalone: true,
  template: `
    <div class="section-heading">
      <p class="section-heading__eyebrow">{{ eyebrow }}</p>
      <h2 class="section-heading__title">{{ title }}</h2>
      @if (subtitle) {
        <p class="section-heading__subtitle">{{ subtitle }}</p>
      }
    </div>
  `,
  styleUrl: './section-heading.component.scss'
})
export class SectionHeadingComponent {
  @Input({ required: true }) eyebrow!: string;
  @Input({ required: true }) title!: string;
  @Input() subtitle?: string;
}
