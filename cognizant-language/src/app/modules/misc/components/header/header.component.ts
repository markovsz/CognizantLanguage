import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MenuItem } from 'primeng/api';
import { AuthService } from 'src/app/shared/services/auth.service';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit{
  name: string = 'name';
  
  items: MenuItem[] | undefined;

  constructor(
    private authService: AuthService,
    private router: Router
  ){
  }
  
  ngOnInit(): void {
    this.items = [
      {
        label: 'Home',
        icon: 'pi pi-home',
        url: '/home'
      },
      {
        label: 'Reader',
        icon: 'pi pi-search',
        url: '/reader'
      },
      {
        label: 'Posts',
        icon: 'pi pi-book',
        url: '/posts/search'
      }
    ];
  }

  signOutGoogle(): void {
    this.authService.signOutGoogle();
    this.router.navigateByUrl('');
  }

  isSessionActive(): boolean{
    return this.authService.hasValidAccessToken();
  }

}
