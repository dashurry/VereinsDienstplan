import { Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from '../auth/auth.service';

@Component({
  selector: 'app-layout',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './layout.html',
})
export class Layout {
  private authService = inject(AuthService);

  memberName = computed(() => {
    const m = this.authService.member();
    return m ? `${m.firstName} ${m.lastName}` : '';
  });

  memberEmail = computed(() => this.authService.member()?.email ?? '');

  navLinks = [
    { path: '/', label: 'Dashboard', icon: '◫', exact: true },
    { path: '/members', label: 'Mitglieder', icon: '⊟', exact: false },
    { path: '/periods', label: 'Perioden', icon: '☰', exact: false },
    { path: '/shifts', label: 'Dienste', icon: '▦', exact: false },
  ];

  onLogout() {
    this.authService.logout();
  }
}
