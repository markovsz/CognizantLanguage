import { Component, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { MenuItem } from 'primeng/api';
import { DialogService } from 'primeng/dynamicdialog';
import { CheckPhraseDialogComponent } from 'src/app/modules/phrases/components/check-phrase-dialog/check-phrase-dialog.component';
import { CheckPhraseDialogParams } from 'src/app/shared/models/phrases/check-phrase-dialog-params';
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
    private dialogService: DialogService,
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

  newPhrase(): void {
    let dialogParams: CheckPhraseDialogParams = {
      phraseText: null
    };
    const dialogRef = this.dialogService.open(CheckPhraseDialogComponent, {
      header: "Check phrase", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '25rem' },
      data: dialogParams
    }); 
    dialogRef.onClose.subscribe((e) => {});
  }
}
