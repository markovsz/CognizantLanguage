import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ViewPostsComponent } from './components/view-posts/view-posts.component';


const routes: Routes = [
  {path: 'post', children:[
    {path: ':id', component: ViewPostsComponent}
  ]},
  {path: 'search', component: ViewPostsComponent}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PostsRoutingModule { }
