import { Inject, Injectable } from '@angular/core';
import { APP_CONFIG } from '../injection-tokens';
import { HttpClient } from '@angular/common/http';
import { AppConfig } from '../models/app-config';
import { Observable } from 'rxjs';
import { Language } from '../models/phrases/language';
import { DetectLanguage } from '../models/phrases/detect-language';

@Injectable({
  providedIn: 'root'
})
export class LanguagesService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) private appConfig: AppConfig
  ) { }

  getLanguageByShortName(shortName: string): Observable<Language>{
    return this.httpClient.get<Language>(`${this.appConfig.apiDomain2Url}/languages?shortName=${shortName}`, {
      headers: {
        "Accept": "application/json",
      }
    })
  }

  getSupportedLanguages(): Observable<Language[]>{
    return this.httpClient.get<Language[]>(`${this.appConfig.apiDomain2Url}/languages`, {
      headers: {
        "Accept": "application/json",
      }
    })
  }

  detectLanguage(content: DetectLanguage): Observable<Language>{
    return this.httpClient.post<Language>(`${this.appConfig.apiDomain2Url}/languages/detect`, content, {
      headers: {
        "Accept": "application/json",
      },
    })
  }
}
