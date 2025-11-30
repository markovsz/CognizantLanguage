import { Component, Input, OnInit } from '@angular/core';
import { DialogService } from 'primeng/dynamicdialog';
import { Observable } from 'rxjs';
import { MemorizedPhrase } from 'src/app/shared/models/phrases/memorized-phrase';
import { ViewMemorizedPhraseDialogComponent } from '../view-memorized-phrase-dialog/view-memorized-phrase-dialog.component';
import { MemorizedPhrasesList } from 'src/app/shared/models/phrases/memorized-phrases-list';
import { PaginatorState } from 'primeng/paginator';
import { MemorizedPhraseParams } from 'src/app/shared/models/phrases/memorized-phrase-params';
import { PhrasesService } from 'src/app/shared/services/phrases.service';

@Component({
  selector: 'app-memorized-phrases-list',
  templateUrl: './memorized-phrases-list.component.html',
  styleUrls: ['./memorized-phrases-list.component.scss']
})
export class MemorizedPhrasesListComponent implements OnInit{
  @Input() params: MemorizedPhraseParams;
  phrases$: Observable<MemorizedPhrasesList>;
  phrasesCount: number = 0;
  first: number = 0;

  constructor(
    private dialogService: DialogService,
    private phrasesService: PhrasesService
  ){
  }

  ngOnInit(): void {
    this.phrases$ = this.phrasesService.getMemorizedPhrases(this.params);
  }
  
  public onDialogOpen(phrase: MemorizedPhrase): void{
    const dialogRef = this.dialogService.open(ViewMemorizedPhraseDialogComponent, {
      header: "Memorized Phrase", 
      modal: true,
      draggable: false,
      resizable: false,
      style: { width: '30rem' },
      data: {
        phrase: phrase
      }
    });
  }

  public loadPage(event: PaginatorState){
    this.first = event.first as number;
    this.params.page = event.page as number;
    ++this.params.page;
    this.phrases$ = this.phrasesService.getMemorizedPhrases(this.params);
  }
}
