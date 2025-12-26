import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Params, Router } from '@angular/router';
import { PostParams } from 'src/app/shared/models/posts/post-params';
import { ParamsService } from 'src/app/shared/services/params.service';

@Component({
  selector: 'app-view-posts',
  templateUrl: './view-posts.component.html',
  styleUrls: ['./view-posts.component.scss']
})
export class ViewPostsComponent implements OnInit{
  public params: PostParams;

  constructor(
    private paramsService: ParamsService,
    private router: Router,
    private route: ActivatedRoute,
  ){
  }

  ngOnInit(): void {
    this.params = {
      content: null,
      resourceName: null,
      phraseId: null,
      page: null,
      size: null
    };
    this.route.queryParams.subscribe(queryParams => {
      console.log('query params: ', queryParams);
      this.params = this.paramsService.toParamsObject(queryParams, this.params);
    });
  }

  applyParams(postParams: PostParams){
    console.log(postParams);
    let queryParams: Params = {
      content: postParams.content,
      resourceName: postParams.resourceName
    };
    let urlWithoutParams = this.router.url.split('?')[0];
    console.log(this.router.url);
    this.router.navigate([urlWithoutParams], {
      queryParams: queryParams,
      queryParamsHandling: 'merge',
    });
  }
}