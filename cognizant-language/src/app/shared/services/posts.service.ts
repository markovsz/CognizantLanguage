import { HttpClient, HttpParams } from "@angular/common/http";
import { Inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ContentItem } from "../models/post-viewer/content-item";
import { ContentItemParams } from "../models/post-viewer/content-item-params";
import { APP_CONFIG } from "../injection-tokens";
import { AppConfig } from "../models/app-config";

@Injectable({
  providedIn: 'root'
})
export class PostsService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) public appConfig: AppConfig
  ) { }

  getContentItems(params: ContentItemParams): Observable<ContentItem[]>{
    let httpParams = new HttpParams();

    let pairs = Object.entries(params);
    for(const param of pairs){
      httpParams = httpParams.append(param[0], param[1])
    }
    return this.httpClient.get<ContentItem[]>(`${this.appConfig.apiDomainUrl}/posts/external/content/items`, {
      params: httpParams
    })
  }
}
