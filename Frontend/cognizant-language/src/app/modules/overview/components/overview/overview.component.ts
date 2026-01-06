import { Component, OnInit } from '@angular/core';
import { AuthService } from 'src/app/shared/services/auth.service';

@Component({
  selector: 'app-overview',
  templateUrl: './overview.component.html',
  styleUrls: ['./overview.component.scss']
})
export class OverviewComponent{
  constructor(private authService: AuthService){}

  redirectHome(): void {
    window.location.href = '/home';
  }

  signInGoogle(){
    this.authService.signInGoogle();
  }

  isSignedIn(): boolean {
    return this.authService.isSignedIn();
  }
}
