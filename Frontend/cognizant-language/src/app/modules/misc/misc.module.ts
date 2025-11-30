import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HeaderComponent } from './components/header/header.component';
import { FooterComponent } from './components/footer/footer.component';
import { MenubarModule } from 'primeng/menubar';
import { AvatarModule } from 'primeng/avatar';
import { ButtonModule } from 'primeng/button';
import { HealthReportComponent } from './components/health-report/health-report.component';



@NgModule({
  declarations: [
    HeaderComponent,
    FooterComponent,
    HealthReportComponent
  ],
  imports: [
    CommonModule,
    MenubarModule,
    AvatarModule,
    ButtonModule
  ],
  exports:[
    HeaderComponent,
    FooterComponent
  ]
})
export class MiscModule { }
