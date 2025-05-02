import { Inject, Injectable } from '@angular/core';
import { APP_CONFIG } from '../injection-tokens';
import { HttpClient, HttpParams } from '@angular/common/http';
import { AppConfig } from '../models/app-config';
import { Observable } from 'rxjs';
import { CreateMemorizedPhrase } from '../models/phrases/create-memorized-phrase';

@Injectable({
  providedIn: 'root'
})
export class PhrasesService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) private appConfig: AppConfig
  ) { }

  createMemorizedPhrase(phrase: CreateMemorizedPhrase): Observable<string>{
    return this.httpClient.post<string>(`${this.appConfig.apiDomain2Url}/phrases/memorized`, phrase, {
      headers: {
        "Content-Type": "application/json",
      }
    });
  }
}
