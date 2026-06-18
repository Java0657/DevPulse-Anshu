import { Component, OnDestroy, OnInit, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { SignalrService } from '../../core/services/signalr.service';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './admin-layout.component.html',
  styleUrl: './admin-layout.component.scss'
})
export class AdminLayoutComponent implements OnInit, OnDestroy {
  private readonly auth = inject(AuthService);
  private readonly signalr = inject(SignalrService);

  readonly username = this.auth.getUsername();
  readonly latestContact = this.signalr.latestContact;

  readonly nav = [
    { path: '/admin/dashboard', label: 'Dashboard' },
    { path: '/admin/projects', label: 'Projects' },
    { path: '/admin/skills', label: 'Skills' },
    { path: '/admin/experience', label: 'Experience' },
    { path: '/admin/contact', label: 'Contact Inbox' }
  ];

  ngOnInit(): void {
    this.signalr.connectAdmin().catch(() => undefined);
  }

  ngOnDestroy(): void {
    this.signalr.disconnect().catch(() => undefined);
  }

  logout(): void {
    this.auth.logout();
  }
}
