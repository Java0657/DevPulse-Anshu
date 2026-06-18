import { Component, inject, signal } from '@angular/core';
import { HttpErrorResponse } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { SectionHeadingComponent } from '../../shared/section-heading/section-heading.component';
import { PortfolioApiService } from '../../core/services/portfolio-api.service';
import { ContactForm } from '../../core/models/portfolio.models';
import { PROFILE } from '../../core/constants/profile.constants';

@Component({
  selector: 'app-contact-section',
  standalone: true,
  imports: [FormsModule, SectionHeadingComponent],
  templateUrl: './contact-section.component.html',
  styleUrl: './contact-section.component.scss'
})
export class ContactSectionComponent {
  private readonly api = inject(PortfolioApiService);

  readonly profile = PROFILE;
  readonly submitting = signal(false);
  readonly success = signal('');
  readonly error = signal('');

  form: ContactForm = {
    name: '',
    email: '',
    subject: '',
    message: ''
  };

  submit(): void {
    this.success.set('');
    this.error.set('');
    this.submitting.set(true);

    this.api.submitContact(this.form).subscribe({
      next: message => {
        this.success.set(message || 'Message sent successfully!');
        this.form = { name: '', email: '', subject: '', message: '' };
        this.submitting.set(false);
      },
      error: (err: HttpErrorResponse) => {
        const body = err.error as { message?: string } | null;
        const msg = body?.message
          ?? (err.status === 429
            ? 'Too many requests. Please wait a few minutes and try again.'
            : 'Failed to send message. Please try again.');
        this.error.set(msg);
        this.submitting.set(false);
      }
    });
  }
}
