import { PaginationParams } from "../pagination-params";
import { Language } from "./language";

export interface MemorizedPhraseParams extends PaginationParams{
    state: string | null;
    sourceLanguage: Language | null;
    targetLanguage: Language | null;
};