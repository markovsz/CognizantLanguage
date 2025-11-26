import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { PhrasesModule } from './modules/phrases/phrases.module';
import { HomeModule } from './modules/home/home.module';

const routes: Routes = [
  {path: 'phrases', loadChildren: () => PhrasesModule},
  {path: 'home', loadChildren: () => HomeModule},
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
