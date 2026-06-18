import { Component, HostListener, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { NAV_LINKS, PROFILE } from '../../core/constants/profile.constants';
import { LiveVisitorBadgeComponent } from '../../shared/live-visitor-badge/live-visitor-badge.component';

@Component({
  selector: 'app-header',
  standalone: true,
  imports: [RouterLink, LiveVisitorBadgeComponent],
  templateUrl: './header.component.html',
  styleUrl: './header.component.scss'
})
export class HeaderComponent {
  readonly profile = PROFILE;
  readonly navLinks = NAV_LINKS;
  readonly menuOpen = signal(false);
  readonly scrolled = signal(false);

  @HostListener('window:scroll')
  onScroll(): void {
    this.scrolled.set(window.scrollY > 24);
  }

  toggleMenu(): void {
    this.menuOpen.update(v => !v);
  }

  closeMenu(): void {
    this.menuOpen.set(false);
  }
}
