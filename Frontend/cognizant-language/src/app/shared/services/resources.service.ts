import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Resource } from '../models/resources/resource';
import { environment } from 'src/environments/environment';

@Injectable({
  providedIn: 'root'
})
export class ResourcesService {
  constructor(
    private httpClient: HttpClient
  ) { }

  getResources(): Observable<Resource[]>{
    return this.httpClient.get<Resource[]>(`${environment.apiUrl}/api/resources`, {
      headers: {
        "Content-Type": "application/json"
      }
    })
  }
}
