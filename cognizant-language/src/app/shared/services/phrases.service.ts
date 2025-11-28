import { Inject, Injectable } from '@angular/core';
import { APP_CONFIG } from '../injection-tokens';
import { HttpClient, HttpParams } from '@angular/common/http';
import { AppConfig } from '../models/app-config';
import { Observable } from 'rxjs';
import { CreateMemorizedPhrase } from '../models/phrases/create-memorized-phrase';
import { TranslatedPhraseParams } from '../models/phrases/translated-phrase-params';
import { MemorizedPhraseParams } from '../models/phrases/memorized-phrase-params';
import { MemorizedPhrasesList } from '../models/phrases/memorized-phrases-list';
import { TranslatedPhrasesList } from '../models/phrases/translated-phrases-list';

@Injectable({
  providedIn: 'root'
})
export class PhrasesService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) private appConfig: AppConfig
  ) { }

  createMemorizedPhrase(phrase: CreateMemorizedPhrase): Observable<string>{
    return this.httpClient.post<string>(`${this.appConfig.apiDomainUrl}/phrases/memorized`, phrase, {
      headers: {
        "Content-Type": "application/json",
      }
    });
  }

  setNewPhraseStage(id: string): Observable<any>{
    return this.httpClient.post(`${this.appConfig.apiDomainUrl}/phrases/memorized/${id}/stage/`, {});
  }

  getTranslatedPhrases(params: TranslatedPhraseParams): Observable<TranslatedPhrasesList>{
    let httpParams = new HttpParams();

    let pairs = Object.entries(params);
    for(const param of pairs){
      if(param[1] != null)
        httpParams = httpParams.append(param[0], param[1]);
    }

    return this.httpClient.get<TranslatedPhrasesList>(`${this.appConfig.apiDomainUrl}/phrases/translated`, {
      params: httpParams
    });
  }

  getMemorizedPhrases(params: MemorizedPhraseParams): Observable<MemorizedPhrasesList>;
  getMemorizedPhrases(params: string): Observable<MemorizedPhrasesList>;
  getMemorizedPhrases(params: MemorizedPhraseParams | string): Observable<MemorizedPhrasesList>{
    if((<MemorizedPhraseParams>params).state != undefined){
      let httpParams = new HttpParams();
  
      let pairs = Object.entries(params);
      for(const param of pairs){
        if(param[1] != null)
          httpParams = httpParams.append(param[0], param[1])
      }
      return this.httpClient.get<MemorizedPhrasesList>(`${this.appConfig.apiDomainUrl}/phrases/memorized`, {
        params: httpParams
      });
    }else{
      return this.httpClient.get<MemorizedPhrasesList>(`${this.appConfig.apiDomainUrl}/phrases/memorized?` + params);
    }
  }
}
