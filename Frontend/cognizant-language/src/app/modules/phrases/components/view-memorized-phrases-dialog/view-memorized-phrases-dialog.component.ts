import { Component, OnInit } from '@angular/core';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { Observable } from 'rxjs';
import { MemorizedPhraseParams } from 'src/app/shared/models/phrases/memorized-phrase-params';
import { MemorizedPhrasesList } from 'src/app/shared/models/phrases/memorized-phrases-list';

@Component({
  selector: 'app-view-memorized-phrases-dialog',
  templateUrl: './view-memorized-phrases-dialog.component.html',
  styleUrls: ['./view-memorized-phrases-dialog.component.scss']
})
export class ViewMemorizedPhrasesDialogComponent implements OnInit{
  phrases$: Observable<MemorizedPhrasesList>
  params: MemorizedPhraseParams;

  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig,
  ){}

  ngOnInit(): void {
    this.params = this.config.data.params;
  }
}
