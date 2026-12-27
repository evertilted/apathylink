import { inject, Injectable, signal } from "@angular/core";
import { OAuthErrorEvent, OAuthService } from "angular-oauth2-oidc";
import { apathyAuthConfig } from "./auth.config";
import { UserClaims } from "./user-claims.model";

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly oauthService = inject(OAuthService);

  readonly authState = signal({ isLoggedIn: false });
  readonly userClaims = signal<UserClaims>( { guid: null, login: null });

  async initialize(): Promise<void> {
    this.oauthService.configure(apathyAuthConfig);

    await this.oauthService.loadDiscoveryDocumentAndTryLogin();
    this.oauthService.setupAutomaticSilentRefresh();

    // to automatically log out in case of refresh token expiration
    // https://deepwiki.com/manfredsteyer/angular-oauth2-oidc/2.5-oauth-events
    this.oauthService.events.subscribe(event => {
      if (event instanceof OAuthErrorEvent && event.type === 'silent_refresh_error') {
            const reason = event.reason as any;
            if (reason?.error === 'invalid_grant' || reason?.params.error === 'invalid_grant') {
                this.oauthService.logOut();
            }
      }
    });

    this.authState.set({ isLoggedIn: this.oauthService.hasValidAccessToken() });
    if (this.authState().isLoggedIn) {
      const claims = this.oauthService.getIdentityClaims() as Record<string, any> | null;
      this.userClaims.set({
        guid: claims?.['sub'],
        login: claims?.['preferred_username']
      });
    }
  }

  logIn(): void {
    this.oauthService.initCodeFlow();
  }

  logOut(): void {
    this.oauthService.logOut();

    this.authState.set({ isLoggedIn: false });
    this.userClaims.set({
      guid: null,
      login: null
    });
  }

  get accessToken(): string | null {
    return this.oauthService.getAccessToken();
  }
}
