import { Component, ElementRef, HostListener, OnInit, ViewChild } from '@angular/core';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { Subscription } from 'rxjs';
import { MemorizedPhrase } from 'src/app/shared/models/phrases/memorized-phrase';
import { MemorizedPhraseParams } from 'src/app/shared/models/phrases/memorized-phrase-params';
import { PhrasesService } from 'src/app/shared/services/phrases.service';

@Component({
  selector: 'app-phrases-memorizer-dialog',
  templateUrl: './phrases-memorizer-dialog.component.html',
  styleUrls: ['./phrases-memorizer-dialog.component.scss']
})
export class PhrasesMemorizerDialogComponent implements OnInit {
  phrases: MemorizedPhrase[] = [];

  curPhraseId: number = -1;
  curPhrase: MemorizedPhrase;
  contextBeforePhrase: string | undefined;
  phraseText: string | undefined = '';
  contextAfterPhrase: string | undefined;
  translation: string | null = '';

  curPhrasesPage: number = 0;
  maxPagesCnt: number = 0;  // will be updated with the first request
  pageSize: number = 1;  // will be updated with the first request

  isMemorized: boolean[] = [];

  params: MemorizedPhraseParams;

  @ViewChild('contextTranslation') contextTranslation: ElementRef;

  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig,
    private phrasesService: PhrasesService
  ){}

  ngOnInit(): void {
    this.params = this.config.data.params;
    let phrasesSub = this.loadPhrasesPage();

    phrasesSub.add(() => {
      this.switchPhrase(1);
    });
  }

  phraseIdToPageId(phraseId: number){  //page id is 1-indexed
    return Math.trunc((phraseId + this.pageSize - 1) / this.pageSize);
  }

  loadPhrasesPage(): Subscription{
    this.params.page = this.curPhrasesPage + 1;
    
    return this.phrasesService.getMemorizedPhrases(this.params)
    .subscribe(e => {
      this.phrases = this.phrases.concat(e.list);
      this.isMemorized = this.isMemorized.concat(Array.from({ length }, () => false));
      
      ++this.curPhrasesPage;
      this.pageSize = e.pageSize;
      this.maxPagesCnt = this.phraseIdToPageId(e.count);
    });
  }

  switchPhrase(step: number){
    if((this.curPhraseId + step) < 0 || (this.curPhraseId + step) >= this.phrases.length)
      return;
    this.curPhraseId += step;

    this.curPhrase = this.phrases[this.curPhraseId];
    this.phraseText = this.curPhrase.translatedPhrase.phrase?.text;
    this.translation = this.curPhrase.translatedPhrase.translation;
    let contextParts = this.divideContextIntoParts(this.curPhrase);
    this.contextBeforePhrase = contextParts[0];
    this.contextAfterPhrase = contextParts[1];

    this.contextTranslation.nativeElement.blur();
  }

  divideContextIntoParts(memorizedPhrase: MemorizedPhrase): [before: string, after: string]{
    let contextText = memorizedPhrase.translatedContextPhrase.phrase?.text;
    let phraseText = memorizedPhrase.translatedPhrase.phrase?.text;
    let phraseLen = phraseText?.length as number;
    let offset = memorizedPhrase.phraseOffset;

    console.log(offset, ' ', phraseLen, ' ', contextText?.length);

    return [
      contextText?.substring(0, offset) as string,
      contextText?.substring(offset + phraseLen, contextText.length) as string
    ];
  }

  previous(){
    this.switchPhrase(-1);
  }
  
  next(){
    this.switchPhrase(1);
    if(this.curPhraseId == (this.phrases.length - 2)  // if it's an element before the last one
      && this.phraseIdToPageId(this.curPhraseId) == this.curPhrasesPage )
      this.loadPhrasesPage();
  }
  
  memorize(){
    let phraseId = this.phrases[this.curPhraseId].id;
    let phraseListId = this.curPhraseId;
    this.phrasesService.setNewPhraseStage(phraseId).subscribe(() => {
      this.isMemorized[phraseListId] = true;
    })
  }

  @HostListener('document:keydown', ['$event'])
  handleTheKeyboardEvent(event: KeyboardEvent) {
    switch (event.key) {
      case "ArrowLeft":
        this.previous();
        event.preventDefault();
        break;
      case "ArrowRight":
        this.next();
        event.preventDefault();
        break;
    }
  }
}
