import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PostsModule } from './modules/posts/posts.module';
import { PhrasesModule } from './modules/phrases/phrases.module';
import { HomeModule } from './modules/home/home.module';
import { PostViewerModule } from './modules/post-viewer/post-viewer.module';
import { OverviewModule } from './modules/overview/overview.module';
import { IsSignedGuard } from './core/interceptors/is-signed.guard';

const routes: Routes = [
  {path: 'posts', loadChildren: () => PostsModule, canActivate: [IsSignedGuard]},
  {path: 'reader', loadChildren: () => PostViewerModule, canActivate: [IsSignedGuard]},
  {path: 'phrases', loadChildren: () => PhrasesModule, canActivate: [IsSignedGuard]},
  {path: 'home', loadChildren: () => HomeModule, canActivate: [IsSignedGuard]},
  {path: '**', loadChildren: () => OverviewModule}
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
