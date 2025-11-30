import { Component, Input, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { MemorizedPhrase } from 'src/app/shared/models/phrases/memorized-phrase';

@Component({
  selector: 'app-view-memorized-phrase-dialog',
  templateUrl: './view-memorized-phrase-dialog.component.html',
  styleUrls: ['./view-memorized-phrase-dialog.component.scss']
})
export class ViewMemorizedPhraseDialogComponent implements OnInit{
  @Input() phrase: MemorizedPhrase;

  public form = new FormGroup({
    phrase: new FormControl({value: '', disabled: true}),
    translation: new FormControl({value: '', disabled: true}),
    sourceLanguage: new FormControl({value: '', disabled: true}),
    targetLanguage: new FormControl({value: '', disabled: true}),
    translationSource: new FormControl({value: '', disabled: true}),
    stage: new FormControl({value: '', disabled: true}),
  });

  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig
  ){}

  ngOnInit(): void {
    this.phrase = this.config.data.phrase;
    console.log(this.phrase);
    this.form.patchValue({
      phrase: this.phrase.translatedPhrase.phrase?.text,
      translation: this.phrase.translatedPhrase.translation,
      sourceLanguage: this.phrase.translatedPhrase.sourceLanguage?.name,
      targetLanguage: this.phrase.translatedPhrase.targetLanguage?.name,
      translationSource: this.phrase.translatedPhrase.translationSource?.name,
      stage: this.phrase.stage,
    });
  }
}
