import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { app_config_object } from 'src/app/shared/data/app-config-object';
import { APP_CONFIG } from 'src/app/shared/injection-tokens';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { PostViewerModule } from "./modules/post-viewer/post-viewer.module";
import { HttpClientModule } from '@angular/common/http';

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    PostViewerModule,
    HttpClientModule
],
  providers: [
    { provide: APP_CONFIG, useValue: app_config_object }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
