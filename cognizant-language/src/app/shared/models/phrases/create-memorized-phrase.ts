import { CreateTranslatedPhrase } from "./create-translated-phrase";

export interface CreateMemorizedPhrase{
    translatedPhraseId: string | null;
    translatedPhrase: CreateTranslatedPhrase | null;
    translatedContentPhraseId: string | null;
    translatedContextPhrase: CreateTranslatedPhrase | null;
    commentary: string;
}