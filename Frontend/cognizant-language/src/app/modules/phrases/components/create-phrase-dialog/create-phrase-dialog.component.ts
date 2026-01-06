import { Component, OnInit } from '@angular/core';
import { FormControl, FormGroup } from '@angular/forms';
import { MessageService } from 'primeng/api';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { CreateMemorizedPhrase } from 'src/app/shared/models/phrases/create-memorized-phrase';
import { Language } from 'src/app/shared/models/phrases/language';
import { TranslationSource } from 'src/app/shared/models/phrases/translation-source';
import { CreatePhraseDialogData } from 'src/app/shared/models/post-viewer/create-phrase-dialog-data';
import { OptionItem } from 'src/app/shared/models/post-viewer/option-item';
import { LanguagesService } from 'src/app/shared/services/languages.service';
import { PhrasesService } from 'src/app/shared/services/phrases.service';
import { TranslationService } from 'src/app/shared/services/translation.service';

@Component({
  selector: 'app-create-phrase-dialog',
  templateUrl: './create-phrase-dialog.component.html',
  styleUrls: ['./create-phrase-dialog.component.scss']
})
export class CreatePhraseDialogComponent implements OnInit{

  public form = new FormGroup({
    phrase: new FormControl(''),
    translation: new FormControl(''),
    translationSource: new FormControl({value: '', disabled: false}),
    resource: new FormControl(''),
    language: new FormControl(''),
    commentary: new FormControl('')
  });

  private phraseText: string = '';

  public languages: Language[];
  public translationSources: TranslationSource[];

  public translationSourceOptions: OptionItem[];
  public initialTranslationSourceOption: OptionItem;
  public curTranslationSourceValue: string;

  public languageOptions: OptionItem[];
  public initialLanguageOption: OptionItem;
  public curLanguageOptionValue: string;
  
  public curResourceValue: string;
  public isPhraseExisting: boolean;

  public translateButtonDisabled: boolean;

  private dialogData: CreatePhraseDialogData;

  constructor(
    public ref: DynamicDialogRef, 
    public config: DynamicDialogConfig,
    private phraseService: PhrasesService,
    private languagesService: LanguagesService,
    private translationService: TranslationService,
    private messageService: MessageService){
  }

  ngOnInit(): void {
    this.dialogData = this.config.data;
    this.curLanguageOptionValue = this.dialogData?.translatedPhrase?.targetLanguage?.shortName as string;
    this.curTranslationSourceValue = this.dialogData?.translatedPhrase?.translationSource?.name as string;
    this.phraseText = this.dialogData?.translatedPhrase?.phrase?.text as string;
    this.form.patchValue({
      phrase: this.dialogData?.translatedPhrase?.phrase?.text,
      language: this.curLanguageOptionValue,
      translationSource: this.curTranslationSourceValue,
      translation: this.dialogData?.translatedPhrase?.translation
    });
    this.updateTranslation();

    this.languagesService.getSupportedLanguages()
    .subscribe(e => {
      this.languages = e;
      this.languageOptions = this.languages.map(e => ({label: e.name as string, value: e.shortName as string}));
    })

    this.translationService.getTranslationSources()
      .subscribe(e => {
        this.translationSources = e;
        this.translationSourceOptions = this.translationSources.map(e => ({label: e.name as string, value: e.name as string}));
      })
  }

  phaseChanged(event: any){
    this.translateButtonDisabled = false;
    this.phraseText = (event.target as HTMLInputElement).value;
  }

  languageChanged(event: any){
    console.log(event);
    this.curLanguageOptionValue = event.value;
    this.updateTranslation();
  }

  translationSourceChanged(event: any){
    console.log(event);
    this.curTranslationSourceValue = event.value;
    this.updateTranslation();
  }

  updateTranslation(){
    console.log(this.phraseText, this.dialogData?.translatedPhrase?.sourceLanguage?.shortName, this.curLanguageOptionValue, this.curTranslationSourceValue)
    this.translationService.translate(
      this.phraseText, 
      this.dialogData?.translatedPhrase?.sourceLanguage?.shortName as string, 
      this.curLanguageOptionValue, 
      this.curTranslationSourceValue
    ).subscribe(e => {
      console.log(e);
      this.form.patchValue({translation: e.translatedText});
    });
    this.translateButtonDisabled = true;
  }

  confirm(){
    let phraseFormField = this.form.value.phrase;
    let translationFormField = this.form.value.translation;
    let languageFormField = this.form.value.language;
    let translationSourceFormField = this.form.value.translationSource;
    if(phraseFormField == undefined || phraseFormField == null ||
      translationFormField == undefined || translationFormField == null)
      return;

    let memPhrase: CreateMemorizedPhrase = {
      translatedPhraseId: this.dialogData.translatedPhrase?.id as string,
      translatedPhrase: {
        phrase: {
          text: phraseFormField
        },
        translation: translationFormField,
        sourceLanguageShort: this.dialogData.translatedPhrase?.sourceLanguage?.shortName as string,
        targetLanguageShort: languageFormField as string,
        translationSource: translationSourceFormField as string
      },
      translatedContextPhraseId: this.dialogData.translatedPhrase?.id as string,
      translatedContextPhrase: {
        phrase: {
          text: phraseFormField
        },
        translation: translationFormField,
        sourceLanguageShort: this.dialogData.translatedPhrase?.sourceLanguage?.shortName as string,
        targetLanguageShort: languageFormField as string,
        translationSource: translationSourceFormField as string
      },
      commentary: ''
    };

    this.phraseService.createMemorizedPhrase(memPhrase)
    .subscribe(
      e => {
        this.ref.close(e);
        this.messageService.add(
          { 
            severity: 'success', 
            summary: 'Success', 
            detail: 'Successfully added', 
            life: 3000 
          }
        );
      },
      e => {
        this.messageService.add(
          { 
            severity: 'danger', 
            summary: 'Error', 
            detail: 'Error occured', 
            life: 3000 
          }
        );
      }
    ) 
  }

  
}
