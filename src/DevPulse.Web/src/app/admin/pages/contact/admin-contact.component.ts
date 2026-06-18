import { Component, OnInit, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { AdminApiService } from '../../../core/services/admin-api.service';
import { ContactMessage } from '../../../core/models/portfolio.models';

@Component({
  selector: 'app-admin-contact',
  standalone: true,
  imports: [DatePipe],
  templateUrl: './admin-contact.component.html',
  styleUrl: './admin-contact.component.scss'
})
export class AdminContactComponent implements OnInit {
  private readonly api = inject(AdminApiService);

  readonly messages = signal<ContactMessage[]>([]);
  readonly unreadOnly = signal(false);

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.api.getContacts(this.unreadOnly()).subscribe(items => this.messages.set(items));
  }

  toggleUnread(): void {
    this.unreadOnly.update(v => !v);
    this.load();
  }

  markRead(id: number): void {
    this.api.markContactRead(id).subscribe(() => this.load());
  }

  remove(id: number): void {
    this.api.deleteContact(id).subscribe(() => this.load());
  }
}
