import { Language } from "../phrases/language";

export interface TranslationResponse{
    translatedText: string;
    sourceLanguage: Language;
}