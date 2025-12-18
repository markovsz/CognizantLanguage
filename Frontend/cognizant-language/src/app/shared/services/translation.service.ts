import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { TranslationResponse } from '../models/translator/translation-response';
import { Observable } from 'rxjs';
import { TranslationSource } from '../models/phrases/translation-source';

import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class TranslationService {
  constructor(
    private httpClient: HttpClient
  ) { }

  public translate(text: string, sourceLanguage: string, targetLanguage: string, translationSource: string): Observable<TranslationResponse>{
    console.log(sourceLanguage);
    return this.httpClient.post<TranslationResponse>(`${environment.apiUrl}/api/translation`, 
    {
      Text: text,
      SourceLanguage: sourceLanguage,
      TargetLanguage: targetLanguage,
      TranslationSource: translationSource
    },
    {
      headers: { 
        "Content-Type": "application/json", 
      }
    });
  }

  public getTranslationSources(): Observable<TranslationSource[]>{
    return this.httpClient.get<TranslationSource[]>(`${environment.apiUrl}/api/translation/sources`);
  }
}
