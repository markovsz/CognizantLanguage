import { HttpClient, HttpParams } from "@angular/common/http";
import { Inject, Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { ContentItems } from "../models/post-viewer/content-items";
import { APP_CONFIG } from "../injection-tokens";
import { AppConfig } from "../models/app-config";
import { Post } from "../models/posts/post";
import { PostParams } from "../models/posts/post-params";
import { Params } from "@angular/router";
import { CreatePost } from "../models/posts/create-post";
import { PaginatedList } from "../models/paginated-list";

@Injectable({
  providedIn: 'root'
})
export class PostsService {
  constructor(
    private httpClient: HttpClient,
    @Inject(APP_CONFIG) public appConfig: AppConfig
  ) { }

  createPost(post: CreatePost): Observable<string>{
    return this.httpClient.post<string>(`${this.appConfig.apiDomainUrl}/posts`, post, {
      headers: {
        "Content-Type": "application/json",
      }
    })
  }

  getContentItemsByUrl(url: string): Observable<ContentItems>{
    let httpParams = new HttpParams();

    httpParams = httpParams.append('url', url);

    return this.httpClient.get<ContentItems>(`${this.appConfig.apiDomainUrl}/posts/external/content/items`, {
      params: httpParams
    })
  }

  getContentItemsByPostId(postId: string): Observable<ContentItems>{
    return this.httpClient.get<ContentItems>(`${this.appConfig.apiDomainUrl}/posts/${postId}/content/items`)
  }

  getPosts(params: string): Observable<PaginatedList<Post>>;
  getPosts(params: Params): Observable<PaginatedList<Post>>;
  getPosts(params: PostParams): Observable<PaginatedList<Post>>;
  getPosts(params: PostParams | Params | string): Observable<PaginatedList<Post>>{
    let httpParams = new HttpParams();

    if(typeof params == 'object'){
      let pairs = Object.entries(params);
      for(const param of pairs){
        console.log('params-: ', param[0], param[1]);
        if(param[1] != null)
          httpParams = httpParams.append(param[0], param[1])
      }
      return this.httpClient.get<PaginatedList<Post>>(`${this.appConfig.apiDomainUrl}/posts/search`, {
        params: httpParams
      })
    }
    else if(typeof params == 'string'){
      return this.httpClient.get<PaginatedList<Post>>(`${this.appConfig.apiDomainUrl}/posts/search?${params}`)
    }
    else{
      return this.httpClient.get<PaginatedList<Post>>(`${this.appConfig.apiDomainUrl}/posts/search`, {
        params: httpParams
      })
    }
  }
}
