import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PhrasesModule } from './modules/phrases/phrases.module';

const routes: Routes = [
  {path: 'phrases', loadChildren: () => PhrasesModule},
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
