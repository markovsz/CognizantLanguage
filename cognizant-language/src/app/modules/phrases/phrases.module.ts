import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';

import { PhrasesRoutingModule } from './phrases-routing.module';

import { ButtonModule } from 'primeng/button';
import { CardModule } from 'primeng/card';
import { DynamicDialogModule } from 'primeng/dynamicdialog';
import { InputTextModule } from 'primeng/inputtext';
import { PaginatorModule } from "primeng/paginator";

import { MemorizedPhrasesListComponent } from './components/memorized-phrases-list/memorized-phrases-list.component';
import { ViewMemorizedPhrasesListComponent } from './components/view-memorized-phrases-list/view-memorized-phrases-list.component';
import { ViewMemorizedPhraseDialogComponent } from './components/view-memorized-phrase-dialog/view-memorized-phrase-dialog.component';


@NgModule({
  declarations: [
    MemorizedPhrasesListComponent,
    ViewMemorizedPhrasesListComponent,
    ViewMemorizedPhraseDialogComponent,
  ],
  imports: [
    CommonModule,
    PhrasesRoutingModule,
    ButtonModule,
    FormsModule,
    ReactiveFormsModule,
    InputTextModule,
    DynamicDialogModule,
    CardModule,
    PaginatorModule
],
  exports: []
})
export class PhrasesModule { }
