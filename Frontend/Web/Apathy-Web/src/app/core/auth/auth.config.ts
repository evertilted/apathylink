import { AuthConfig } from "angular-oauth2-oidc";

export const apathyAuthConfig: AuthConfig = {
  issuer: 'http://localhost:8080/realms/apathy-web',
  redirectUri: window.location.origin + '/callback',
  postLogoutRedirectUri: window.location.origin + '/',
  clientId: 'apathy-public',
  'responseType': 'code',
  'scope': 'openid profile email',
  requireHttps: false,
  disablePKCE: false,
  showDebugInformation: true
}
