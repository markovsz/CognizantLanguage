import { NgModule } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatDialogModule } from '@angular/material/dialog';
import { MatInputModule } from '@angular/material/input';
import { ReactiveFormsModule } from '@angular/forms';
import { DialogModule } from 'primeng/dialog';
import { ButtonModule } from 'primeng/button';
import { DialogService, DynamicDialogModule } from 'primeng/dynamicdialog';
import { DropdownModule } from 'primeng/dropdown';
import { TableModule } from 'primeng/table';
import { ToastModule } from 'primeng/toast';

import { PostViewerRoutingModule } from './post-viewer-routing.module';
import { PostContentPanelComponent } from './components/post-content-panel/post-content-panel.component';
import { PostContentItemComponent } from './components/post-content-item/post-content-item.component';
import { CreatePhraseDialogComponent } from './components/create-phrase-dialog/create-phrase-dialog.component';
import { PostViewerWidgetComponent } from './components/post-viewer-widget/post-viewer-widget.component';
import { ChoosePostSourceDialogComponent } from './components/choose-post-source-dialog/choose-post-source-dialog.component';
import { ExistingPhrasesChoicelistDialogComponent } from './components/existing-phrases-choicelist-dialog/existing-phrases-choicelist-dialog.component';
import { MessageService } from 'primeng/api';
import { PanelModule } from 'primeng/panel'
import { DividerModule } from 'primeng/divider';
import { InputTextModule } from 'primeng/inputtext';


@NgModule({
  declarations: [
    PostContentPanelComponent,
    PostContentItemComponent,
    CreatePhraseDialogComponent,
    ChoosePostSourceDialogComponent,
    PostViewerWidgetComponent,
    ExistingPhrasesChoicelistDialogComponent
  ],
  imports: [
    CommonModule,
    PostViewerRoutingModule,
    MatButtonModule,
    MatIconModule,
    MatInputModule,
    MatDialogModule,
    ReactiveFormsModule,
    MatFormFieldModule,
    DialogModule,
    ButtonModule,
    DynamicDialogModule,
    DropdownModule,
    TableModule,
    ToastModule,
    PanelModule,
    DividerModule,
    InputTextModule
  ],
  exports: [
    PostContentPanelComponent,
    PostViewerWidgetComponent,
  ],
  providers:[
    DialogService,
    MessageService
  ]
})
export class PostViewerModule { }
