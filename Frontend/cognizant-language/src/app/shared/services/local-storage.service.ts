import { Injectable } from '@angular/core';
import { Language } from '../models/phrases/language';
import { TranslationSource } from '../models/phrases/translation-source';

@Injectable({
  providedIn: 'root'
})
export class LocalStorageService {
  constructor() { }

  
  public setDefaultTranslationSource(translationSource: TranslationSource){
    localStorage.setItem('default-translation-source', JSON.stringify(translationSource));
  }

  public getDefaultTranslationSource(): TranslationSource | null{
    let translationSourceRaw = localStorage.getItem('default-translation-source') as string;
    return JSON.parse(translationSourceRaw) as TranslationSource | null;
  }
  
  public setDefaultTargetLanguage(language: Language){
    localStorage.setItem('default-target-language', JSON.stringify(language));
  }

  public getDefaultTargetLanguage(): Language | null{
    let languageRaw = localStorage.getItem('default-target-language') as string;
    return JSON.parse(languageRaw) as Language | null;
  }
}
