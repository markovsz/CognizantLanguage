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
import { MemorizedPhrasesPreviewCardComponent } from './components/memorized-phrases-preview-card/memorized-phrases-preview-card.component';
import { PhrasesMemorizerDialogComponent } from './components/phrases-memorizer-dialog/phrases-memorizer-dialog.component';
import { ViewMemorizedPhrasesDialogComponent } from './components/view-memorized-phrases-dialog/view-memorized-phrases-dialog.component';


@NgModule({
  declarations: [
    MemorizedPhrasesListComponent,
    ViewMemorizedPhrasesListComponent,
    ViewMemorizedPhraseDialogComponent,
    MemorizedPhrasesPreviewCardComponent,
    PhrasesMemorizerDialogComponent,
    ViewMemorizedPhrasesDialogComponent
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
  exports: [
    MemorizedPhrasesPreviewCardComponent
  ]
})
export class PhrasesModule { }
