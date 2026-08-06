import { inject, Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { Member, UpdateMemberRequest } from '../../shared/models';

@Injectable({ providedIn: 'root' })
export class MemberService {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}/members`;

  private membersState = signal<Member[]>([]);
  private loadingState = signal(false);
  private errorState = signal('');

  readonly members = this.membersState.asReadonly();
  readonly isLoading = this.loadingState.asReadonly();
  readonly error = this.errorState.asReadonly();

  load(): void {
    this.loadingState.set(true);
    this.errorState.set('');

    this.http.get<Member[]>(this.baseUrl).subscribe({
      next: (members) => {
        this.membersState.set(members);
        this.loadingState.set(false);
      },
      error: () => {
        this.errorState.set('Mitglieder konnten nicht geladen werden.');
        this.loadingState.set(false);
      },
    });
  }

  update(id: string, request: UpdateMemberRequest) {
    return this.http.put<Member>(`${this.baseUrl}/${id}`, request).pipe(
      tap((updated) =>
        this.membersState.update((list) =>
          list.map((m) => (m.id === id ? updated : m)),
        ),
      ),
    );
  }

  remove(id: string) {
    return this.http.delete<void>(`${this.baseUrl}/${id}`).pipe(
      tap(() =>
        this.membersState.update((list) => list.filter((m) => m.id !== id)),
      ),
    );
  }
}
