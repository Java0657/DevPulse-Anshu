import { Component, OnInit, inject } from '@angular/core';
import { SignalrService } from '../../core/services/signalr.service';

@Component({
  selector: 'app-live-visitor-badge',
  standalone: true,
  template: `
    <div class="badge" title="Live visitors via SignalR">
      <span class="dot"></span>
      {{ count() }} online
    </div>
  `,
  styles: [`
    .badge {
      display: inline-flex;
      align-items: center;
      gap: 0.4rem;
      padding: 0.35rem 0.65rem;
      border-radius: 999px;
      background: rgba(34, 197, 94, 0.1);
      border: 1px solid rgba(34, 197, 94, 0.3);
      color: #86efac;
      font-size: 0.78rem;
      font-family: var(--font-mono);
    }
    .dot {
      width: 7px;
      height: 7px;
      border-radius: 50%;
      background: #22c55e;
      animation: pulse 1.5s infinite;
    }
    @keyframes pulse {
      0%, 100% { opacity: 1; }
      50% { opacity: 0.35; }
    }
  `]
})
export class LiveVisitorBadgeComponent implements OnInit {
  private readonly signalr = inject(SignalrService);
  readonly count = this.signalr.liveVisitors;

  ngOnInit(): void {
    this.signalr.connectPublic().catch(() => undefined);
  }
}
