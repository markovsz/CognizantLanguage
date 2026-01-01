import { Component } from '@angular/core';
import { OAuthService } from 'angular-oauth2-oidc';
import { oauthConfig } from './shared/auth-config';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  title = 'cognizant-language';

  constructor(private oauthService: OAuthService) {
    this.oauthService.configure(oauthConfig);
    this.oauthService.loadDiscoveryDocumentAndTryLogin().then(() => {
    });

    this.oauthService.setupAutomaticSilentRefresh();
  }

  isSignedIn(): boolean {
    return this.oauthService.getAccessToken() != null;
  }
}
