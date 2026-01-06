import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { DialogService } from 'primeng/dynamicdialog';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { ExistingPhrasesChoicelistDialogComponent } from 'src/app/modules/post-viewer/components/existing-phrases-choicelist-dialog/existing-phrases-choicelist-dialog.component';
import { CheckPhraseDialogParams } from 'src/app/shared/models/phrases/check-phrase-dialog-params';
import { Language } from 'src/app/shared/models/phrases/language';
import { TranslatedPhrase } from 'src/app/shared/models/phrases/translated-phrase';
import { TranslatedPhrasesList } from 'src/app/shared/models/phrases/translated-phrases-list';
import { TranslationSource } from 'src/app/shared/models/phrases/translation-source';
import { CreatePhraseDialogData } from 'src/app/shared/models/post-viewer/create-phrase-dialog-data';
import { PhrasesChoicelistDialogData } from 'src/app/shared/models/post-viewer/phrases-choicelist-dialog-data';
import { LanguagesService } from 'src/app/shared/services/languages.service';
import { PhrasesService } from 'src/app/shared/services/phrases.service';
import { CreatePhraseDialogComponent } from '../create-phrase-dialog/create-phrase-dialog.component';

@Component({
  selector: 'app-check-phrase-dialog',
  templateUrl: './check-phrase-dialog.component.html',
  styleUrls: ['./check-phrase-dialog.component.scss']
})
export class CheckPhraseDialogComponent implements OnInit{

  public form = new FormGroup({
    phrase: new FormControl('')
  });

  private dialogData: CheckPhraseDialogParams;

  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig,
    private phrasesService: PhrasesService,
    private languagesService: LanguagesService,
    private dialogService: DialogService){
  }

  ngOnInit(): void {
    this.dialogData = this.config.data;
    
    this.form.patchValue({
      phrase: this.dialogData?.phraseText
    });
  }

  confirm(){
    let phraseText = this.form.value.phrase as string;
    if(phraseText == undefined || phraseText == null)
      return;

    let defaultTargetLanguageStr = localStorage.getItem('default-target-language') as string;
    if(defaultTargetLanguageStr == undefined)
      throw new Error('default translation source is not found');
    let defaultTargetLanguage: Language | null = JSON.parse(defaultTargetLanguageStr) as Language | null;
    
    let defaultTranslationSourceStr = localStorage.getItem('default-translation-source') as string;
    if(defaultTranslationSourceStr == undefined)
      throw new Error('default translation source is not found');
    let defaultTranslationSource: TranslationSource | null = JSON.parse(defaultTranslationSourceStr) as TranslationSource | null;


    this.languagesService.detectLanguage({
      text: phraseText,
      translationSource: defaultTranslationSource?.name as string
    }).subscribe(t => {
      this.phrasesService.getTranslatedPhrases({
        phraseId: null,
        phraseText: phraseText,
        sourceLanguage: t.shortName,
        targetLanguage: defaultTargetLanguage!.shortName as string,
      }).subscribe((r: TranslatedPhrasesList) => {

        
        let callback = (data: CreatePhraseDialogData | null) => {
          const dialogRef = this.dialogService.open(CreatePhraseDialogComponent, {
            header: "Add New Phrase", 
            modal: true,
            draggable: false,
            resizable: false,
            style: { width: '30rem' },
            data: data
          }); 
          dialogRef.onClose.subscribe(e => {
    
          })
        }

        if(r.count == 0){
          let createPhraseDialogData: CreatePhraseDialogData = {
            translatedPhrase: {
              id: null,
              phrase: {
                id: null,
                text: phraseText
              },
              sourceLanguage: t,
              targetLanguage: defaultTargetLanguage,
              translation: null,
              translationSource: defaultTranslationSource
            }
          };
          callback(createPhraseDialogData);
        }else{
          let phrasesChoicelistDialogData: PhrasesChoicelistDialogData = {
            phrases: r.list
          };
          const dialogRef = this.dialogService.open(ExistingPhrasesChoicelistDialogComponent, {
            header: "Maybe one of these",
            modal: true,
            draggable: false,
            resizable: false,
            style: { width: '25rem' },
            data: phrasesChoicelistDialogData
          });
          dialogRef.onClose.subscribe((chosenPhrase: TranslatedPhrase) => {
            console.log(chosenPhrase);
            if(chosenPhrase != null){
              let createPhraseDialogData: CreatePhraseDialogData = {
                translatedPhrase: chosenPhrase
              };
              console.log('after existing list ', createPhraseDialogData);
              callback(createPhraseDialogData);
            }
          })
        }
      })
    })
  }
}
