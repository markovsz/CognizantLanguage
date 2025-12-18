import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Language } from '../models/phrases/language';
import { DetectLanguage } from '../models/phrases/detect-language';

import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class LanguagesService {
  constructor(
    private httpClient: HttpClient
  ) { }

  getLanguageByShortName(shortName: string): Observable<Language>{
    return this.httpClient.get<Language>(`${environment.apiUrl}/api/languages?shortName=${shortName}`, {
      headers: {
        "Accept": "application/json",
      }
    })
  }

  getSupportedLanguages(): Observable<Language[]>{
    return this.httpClient.get<Language[]>(`${environment.apiUrl}/api/languages`, {
      headers: {
        "Accept": "application/json",
      }
    })
  }

  detectLanguage(content: DetectLanguage): Observable<Language>{
    return this.httpClient.post<Language>(`${environment.apiUrl}/api/languages/detect`, content, {
      headers: {
        "Accept": "application/json",
      },
    })
  }
}
