import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { MemberService } from './member.service';
import { AuthService } from '../../core/auth/auth.service';
import { Member } from '../../shared/models';

@Component({
  selector: 'app-member-list',
  imports: [DatePipe],
  templateUrl: './member-list.html',
})
export class MemberList implements OnInit {
  private memberService = inject(MemberService);
  private authService = inject(AuthService);

  readonly members = this.memberService.members;
  readonly isLoading = this.memberService.isLoading;
  readonly error = this.memberService.error;
  readonly isAdmin = this.authService.isAdmin;
  readonly currentMemberId = computed(() => this.authService.member()?.id ?? null);

  readonly confirmingId = signal<string | null>(null);
  readonly actionError = signal('');

  ngOnInit(): void {
    this.memberService.load();
  }

  askDelete(id: string): void {
    this.actionError.set('');
    this.confirmingId.set(id);
  }

  cancelDelete(): void {
    this.confirmingId.set(null);
  }

  confirmDelete(member: Member): void {
    this.memberService.remove(member.id).subscribe({
      next: () => this.confirmingId.set(null),
      error: (err) => {
        this.confirmingId.set(null);
        this.actionError.set(
          err.status === 409
            ? err.error
            : 'Mitglied konnte nicht gelöscht werden.',
        );
      },
    });
  }
}
