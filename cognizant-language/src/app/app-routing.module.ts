import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PostsModule } from './modules/posts/posts.module';
import { PhrasesModule } from './modules/phrases/phrases.module';
import { HomeModule } from './modules/home/home.module';
import { PostViewerModule } from './modules/post-viewer/post-viewer.module';
import { OverviewModule } from './modules/overview/overview.module';

const routes: Routes = [
  {path: 'posts', loadChildren: () => PostsModule},
  {path: 'reader', loadChildren: () => PostViewerModule},
  {path: 'phrases', loadChildren: () => PhrasesModule},
  {path: 'home', loadChildren: () => HomeModule},
  {path: '**', loadChildren: () => OverviewModule}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
