import { Component, Input, OnInit } from '@angular/core';
import { PaginatorState } from 'primeng/paginator';
import { Observable } from 'rxjs';
import { PaginatedList } from 'src/app/shared/models/paginated-list';
import { Post } from 'src/app/shared/models/posts/post';
import { PostParams } from 'src/app/shared/models/posts/post-params';
import { PostsService } from 'src/app/shared/services/posts.service';

@Component({
  selector: 'app-posts-list',
  templateUrl: './posts-list.component.html',
  styleUrls: ['./posts-list.component.scss']
})
export class PostsListComponent implements OnInit {
  @Input() params: PostParams;
  posts$: Observable<PaginatedList<Post>>;
  first: number = 0;

  constructor( private postsService: PostsService ){
  }

  ngOnInit(): void {
    this.posts$ = this.postsService.getPosts(this.params);
  }

  public loadPage(event: PaginatorState){
    this.params.page = event.page as number;
    this.first = event.first as number;
    ++this.params.page;
    this.posts$ = this.postsService.getPosts(this.params);
  }
}
