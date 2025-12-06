import { Component, Input, OnInit } from '@angular/core';
import { DialogService } from 'primeng/dynamicdialog';
import { PhrasesService } from 'src/app/shared/services/phrases.service';
import { MemorizedPhraseParams } from 'src/app/shared/models/phrases/memorized-phrase-params';
import { PhrasesMemorizerDialogComponent } from '../phrases-memorizer-dialog/phrases-memorizer-dialog.component';
import { ViewMemorizedPhrasesDialogComponent } from '../view-memorized-phrases-dialog/view-memorized-phrases-dialog.component';

@Component({
  selector: 'app-memorized-phrases-preview-card',
  templateUrl: './memorized-phrases-preview-card.component.html',
  styleUrls: ['./memorized-phrases-preview-card.component.scss']
})
export class MemorizedPhrasesPreviewCardComponent implements OnInit{
  @Input() text: string;
  @Input("phrases-state-filter") state: string;
  @Input("show-only") showOnly: boolean = false;

  count: number;

  constructor(
    private dialogService: DialogService,
    private phrasesService: PhrasesService
  ){}

  ngOnInit(): void {
    let params: MemorizedPhraseParams = {
      state: this.state,
      sourceLanguage: null,
      targetLanguage: null,
      page: null,
      size: null
    }
    this.phrasesService.getMemorizedPhrases(params)
    .subscribe(e => {
      this.count = e.count;
    });
  }
  
  showAll(){
    let params: MemorizedPhraseParams = {
      state: this.state,
      sourceLanguage: null,
      targetLanguage: null,
      page: null,
      size: null
    }
    let dialogRef = this.dialogService.open(ViewMemorizedPhrasesDialogComponent, {
      header: "Memorized phrases", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '100vw' },
      data: {
        params: params
      }
    });
  }
  
  repeatAll(){
    let params: MemorizedPhraseParams = {
      state: this.state,
      sourceLanguage: null,
      targetLanguage: null,
      page: null,
      size: null
    };

    let dialogRef = this.dialogService.open(PhrasesMemorizerDialogComponent, {
      header: "Phrases memorizer", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '30rem' },
      data: {
        params: params
      }
    });
  }
}
