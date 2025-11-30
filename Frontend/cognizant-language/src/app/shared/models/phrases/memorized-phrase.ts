import { TranslatedPhrase } from "./translated-phrase";

export interface MemorizedPhrase{
    id: string,
    translatedPhrase: TranslatedPhrase;
    phraseOffset: number;
    translatedContextPhrase: TranslatedPhrase;
    stage: string;
    stageTimestamp: Date;
    userId: string;
    commentary: string;
    state: string;
    hoursUntilExpired: number;
};