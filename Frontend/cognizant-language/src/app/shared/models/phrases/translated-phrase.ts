import { Language } from "./language";
import { Phrase } from "./phrase";
import { TranslationSource } from "./translation-source";

export interface TranslatedPhrase{
    id: string | null;
    phrase: Phrase | null;
    sourceLanguage: Language | null;
    targetLanguage: Language | null;
    translation: string | null;
    translationSource: TranslationSource | null;
};