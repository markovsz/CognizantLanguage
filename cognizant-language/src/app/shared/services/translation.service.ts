import { HttpClient } from '@angular/common/http';
import { Inject, Injectable } from '@angular/core';
import { AppConfig } from '../models/app-config';
import { APP_CONFIG } from '../injection-tokens';
import { TranslationResponse } from '../models/translator/translation-response';
import { Observable } from 'rxjs';
import { TranslationSource } from '../models/phrases/translation-source';

@Injectable({
  providedIn: 'root'
})
export class TranslationService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) private appConfig: AppConfig
  ) { }

  public translate(text: string, sourceLanguage: string, targetLanguage: string, translationSource: string): Observable<TranslationResponse>{
    console.log(sourceLanguage);
    return this.httpClient.post<TranslationResponse>(`${this.appConfig.apiDomain2Url}/translation`, 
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
    return this.httpClient.get<TranslationSource[]>(`${this.appConfig.apiDomain2Url}/translation/sources`);
  }
}
