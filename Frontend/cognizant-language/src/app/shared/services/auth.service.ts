import { Injectable } from '@angular/core';

import { AuthConfig, OAuthEvent, OAuthService } from 'angular-oauth2-oidc';
import { Observable } from 'rxjs';


const oauthConfig: AuthConfig = {
  issuer: 'https://localhost/',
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


@Injectable({
  providedIn: 'root'
})
export class AuthService {
  constructor(
    private oauthService: OAuthService
  ) { 
    oauthService.configure(oauthConfig);
    oauthService.setupAutomaticSilentRefresh();
    this.getEventsObservable().subscribe(e => {
      console.log(e);
    })
    console.log(window.location.origin);
    oauthService.loadDiscoveryDocumentAndTryLogin().then(() => {
      if(!oauthService.hasValidAccessToken()){
        this.oauthService.logOut();
        this.oauthService.initCodeFlow();
      }
    });
  }

  signInGoogle() {
    this.oauthService.initCodeFlow();
  }

  signOutGoogle() {
    this.oauthService.logOut();
  }

  hasValidAccessToken(): boolean {
    return this.oauthService.hasValidAccessToken();
  }

  getEventsObservable(): Observable<OAuthEvent> {
    return this.oauthService.events;
  }

  get accessToken() {
    return this.oauthService.getAccessToken();
  }

  get refreshToken() {
    return this.oauthService.getRefreshToken();
  }
}
