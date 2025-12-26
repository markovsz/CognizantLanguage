import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { PostViewerModule } from "./modules/post-viewer/post-viewer.module";
import { HTTP_INTERCEPTORS, HttpClientModule } from '@angular/common/http';
import { MiscModule } from './modules/misc/misc.module';
import { OAuthModule } from 'angular-oauth2-oidc';
import { AuthInterceptor } from './core/interceptors/auth.interceptor';

@NgModule({
  declarations: [
    AppComponent
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    PostViewerModule,
    HttpClientModule,
    MiscModule,
    OAuthModule.forRoot()
],
  providers: [
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
