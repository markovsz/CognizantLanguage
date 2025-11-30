import { CreatePhrase } from "./create-phrase"

export interface CreateTranslatedPhrase{
    phrase: CreatePhrase;
    sourceLanguageShort: string;
    targetLanguageShort: string;
    translation: string;
    translationSource: string;
}