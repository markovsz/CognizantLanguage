import { Inject, Injectable } from '@angular/core';
import { AppConfig } from '../models/app-config';
import { HttpClient } from '@angular/common/http';
import { APP_CONFIG } from '../injection-tokens';
import { Observable } from 'rxjs';
import { Resource } from '../models/resources/resource';

@Injectable({
  providedIn: 'root'
})
export class ResourcesService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) private appConfig: AppConfig
  ) { }

  getResources(): Observable<Resource[]>{
    return this.httpClient.get<Resource[]>(`${this.appConfig.apiDomainUrl}/resources`, {
      headers: {
        "Content-Type": "application/json"
      }
    })
  }
}
