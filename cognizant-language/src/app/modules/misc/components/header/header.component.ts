import { Component, OnInit } from '@angular/core';
import { MenuItem } from 'primeng/api';

@Component({
  selector: 'app-header',
  templateUrl: './header.component.html',
  styleUrls: ['./header.component.scss']
})
export class HeaderComponent implements OnInit{
  name: string = 'name';
  
  items: MenuItem[] | undefined;

  constructor(){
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
}
