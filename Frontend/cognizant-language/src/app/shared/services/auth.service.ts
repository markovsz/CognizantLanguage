import { Injectable } from '@angular/core';

import { OAuthEvent, OAuthService } from 'angular-oauth2-oidc';
import { Observable } from 'rxjs';

import { oauthConfig } from '../auth-config';


@Injectable({
  providedIn: 'root'
})
export class AuthService {
  constructor(
    private oauthService: OAuthService
  ) { 
    this.getEventsObservable().subscribe(e => {
      console.log(e);
    })
    console.log(window.location.origin);
  }

  signInGoogle() {
    this.oauthService.configure(oauthConfig);
    this.oauthService.loadDiscoveryDocument();
    this.oauthService.initLoginFlow('');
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

  isSignedIn(): boolean{
    return this.oauthService.getAccessToken() != null;
  }

  get accessToken() {
    return this.oauthService.getAccessToken();
  }

  get refreshToken() {
    return this.oauthService.getRefreshToken();
  }
}
