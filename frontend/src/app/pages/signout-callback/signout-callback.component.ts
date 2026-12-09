import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-signout-callback',
  template: `
    <div class="page-container empty-state">
      <div class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></div>
      Signing you out...
    </div>
  `
})
export class SignoutCallbackComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  constructor() {
    void this.complete();
  }

  private async complete(): Promise<void> {
    await this.auth.signoutCallback();
    await this.router.navigateByUrl('/');
  }
}
