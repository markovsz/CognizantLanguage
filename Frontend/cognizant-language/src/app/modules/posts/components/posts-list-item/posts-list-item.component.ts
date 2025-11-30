import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';
import { PostSourceType } from 'src/app/shared/enums/post-source-type';
import { PostViewerParams } from 'src/app/shared/models/post-viewer/post-viewer-params';
import { Post } from 'src/app/shared/models/posts/post';

@Component({
  selector: 'app-posts-list-item',
  templateUrl: './posts-list-item.component.html',
  styleUrls: ['./posts-list-item.component.scss']
})
export class PostsListItemComponent{
  @Input() post: Post;

  constructor(
    private router: Router
  ){
  }

  openInReader(){
    let params: PostViewerParams = {
      post_type: PostSourceType.Saved,
      post_id: this.post.id
    };
    this.router.navigate([`/reader`], {queryParams: params});
  }
}
