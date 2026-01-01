import { AuthConfig } from 'angular-oauth2-oidc';
import { environment } from 'src/environments/environment';


export const oauthConfig: AuthConfig = {
  issuer: environment.apiUrl + '/',
  strictDiscoveryDocumentValidation: false,
  redirectUri: window.location.origin,
  clientId: 'cognizant_language',
  responseType: 'code',
  scope: 'openid offline_access',
  showDebugInformation: false,
  timeoutFactor: 0.75,
  sessionChecksEnabled: true,
  useHttpBasicAuth: false
};