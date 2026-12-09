import { Component, inject } from '@angular/core';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-signin-callback',
  template: `
    <div class="page-container empty-state">
      <div class="spinner-border spinner-border-sm me-2" role="status" aria-hidden="true"></div>
      Signing you in...
    </div>
  `
})
export class SigninCallbackComponent {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  constructor() {
    void this.complete();
  }

  private async complete(): Promise<void> {
    try {
      const returnUrl = await this.auth.signinCallback();
      await this.router.navigateByUrl(returnUrl);
    } catch {
      await this.router.navigateByUrl('/');
    }
  }
}
