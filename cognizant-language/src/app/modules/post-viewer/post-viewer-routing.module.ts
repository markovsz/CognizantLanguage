import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PostViewerWidgetComponent } from './components/post-viewer-widget/post-viewer-widget.component';

const routes: Routes = [
  {path: "**", component: PostViewerWidgetComponent}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PostViewerRoutingModule { }
