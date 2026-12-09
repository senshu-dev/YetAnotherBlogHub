import { computed, inject, Injectable, signal } from '@angular/core';
import { User, UserManager, WebStorageStateStore } from 'oidc-client-ts';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly userManager = new UserManager({
    authority: environment.identityUrl,
    client_id: environment.clientId,
    redirect_uri: `${environment.appUrl}/signin-callback`,
    post_logout_redirect_uri: `${environment.appUrl}/signout-callback`,
    silent_redirect_uri: `${environment.appUrl}/silent-refresh.html`,
    response_type: 'code',
    scope: environment.scope,
    automaticSilentRenew: true,
    loadUserInfo: true,
    monitorSession: false,
    userStore: new WebStorageStateStore({ store: window.sessionStorage })
  });

  private readonly currentUser = signal<User | null>(null);

  readonly user = this.currentUser.asReadonly();
  readonly isAuthenticated = computed(() => this.currentUser() !== null);
  readonly userId = computed(() => this.currentUser()?.profile.sub ?? null);
  readonly displayName = computed(() => {
    const profile = this.currentUser()?.profile;
    return profile?.name ?? profile?.preferred_username ?? profile?.sub ?? 'reader';
  });

  constructor() {
    this.userManager.events.addUserLoaded((user) => this.currentUser.set(user));
    this.userManager.events.addUserUnloaded(() => this.currentUser.set(null));
    this.userManager.events.addAccessTokenExpired(() => {
      void this.userManager.signinSilent().catch(() => this.currentUser.set(null));
    });
  }

  async init(): Promise<void> {
    const user = await this.userManager.getUser();

    if (!user) {
      this.currentUser.set(null);
      return;
    }

    if (!user.expired) {
      this.currentUser.set(user);
      return;
    }

    try {
      const renewed = await this.userManager.signinSilent();
      this.currentUser.set(renewed ?? null);
    } catch {
      this.currentUser.set(null);
    }
  }

  getAccessToken(): Promise<string | null> {
    return this.userManager.getUser().then(async (user) => {
      if (!user) return null;

      if (!user.expired) return user.access_token;

      try {
        const renewed = await this.userManager.signinSilent();
        return renewed?.access_token ?? null;
      } catch {
        return null;
      }
    });
  }

  signinRedirect(returnUrl = '/'): Promise<void> {
    return this.userManager.signinRedirect({ state: { returnUrl } });
  }

  async signinCallback(): Promise<string> {
    const user = await this.userManager.signinCallback();
    const state = user?.state as { returnUrl?: string } | undefined;
    this.currentUser.set(user ?? null);
    return state?.returnUrl ?? '/';
  }

  async signoutRedirect(): Promise<void> {
    const user = await this.userManager.getUser();
    await this.userManager.signoutRedirect({ id_token_hint: user?.id_token });
  }

  async signoutCallback(): Promise<void> {
    await this.userManager.signoutCallback();
    this.currentUser.set(null);
  }
}
