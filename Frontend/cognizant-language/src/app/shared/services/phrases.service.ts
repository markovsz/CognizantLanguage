import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateMemorizedPhrase } from '../models/phrases/create-memorized-phrase';
import { MemorizedPhraseParams } from '../models/phrases/memorized-phrase-params';
import { MemorizedPhrasesList } from '../models/phrases/memorized-phrases-list';
import { TranslatedPhraseParams } from '../models/phrases/translated-phrase-params';
import { TranslatedPhrasesList } from '../models/phrases/translated-phrases-list';

import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class PhrasesService {
  constructor(
    private httpClient: HttpClient
  ) { }

  createMemorizedPhrase(phrase: CreateMemorizedPhrase): Observable<string>{
    return this.httpClient.post<string>(`${environment.apiUrl}/api/phrases/memorized`, phrase, {
      headers: {
        "Content-Type": "application/json",
      }
    });
  }

  setNewPhraseStage(id: string): Observable<any>{
    return this.httpClient.post(`${environment.apiUrl}/api/phrases/memorized/${id}/stage/`, {});
  }

  getTranslatedPhrases(params: TranslatedPhraseParams): Observable<TranslatedPhrasesList>{
    let httpParams = new HttpParams();

    let pairs = Object.entries(params);
    for(const param of pairs){
      if(param[1] != null)
        httpParams = httpParams.append(param[0] as string, param[1] as string);
    }

    return this.httpClient.get<TranslatedPhrasesList>(`${environment.apiUrl}/api/phrases/translated`, {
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
          httpParams = httpParams.append(param[0] as string, param[1] as string)
      }
      return this.httpClient.get<MemorizedPhrasesList>(`${environment.apiUrl}/api/phrases/memorized`, {
        params: httpParams
      });
    }else{
      return this.httpClient.get<MemorizedPhrasesList>(`${environment.apiUrl}/api/phrases/memorized?` + params);
    }
  }
}
