import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ViewMemorizedPhrasesListComponent } from './components/view-memorized-phrases-list/view-memorized-phrases-list.component';

const routes: Routes = [
  {path: 'memorized', children: [
    {path: 'list', component: ViewMemorizedPhrasesListComponent},
  ]}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class PhrasesRoutingModule { }
